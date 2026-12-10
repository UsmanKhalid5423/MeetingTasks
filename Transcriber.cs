using System.Text;
using System.Text.RegularExpressions;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using Whisper.net;
using Whisper.net.Ggml;

namespace MeetingTasks;

/// <summary>
/// Speech to text on this PC with Whisper (whisper.cpp). Audio never leaves the machine.
/// Each recording has two tracks, so speakers are labeled: you (mic) and the others (computer audio).
/// </summary>
public static partial class Transcriber
{
    public static readonly string[] Models = ["base", "small", "medium", "turbo"];

    private sealed record Line(TimeSpan Start, TimeSpan End, string Speaker, string Text, bool FromMic);

    public static string ModelPath(string model) => Path.Combine(Store.Folder, "models", $"ggml-{model}.bin");

    public static async Task EnsureModelAsync(string model, Action<string> status, CancellationToken ct)
    {
        var path = ModelPath(model);
        if (File.Exists(path)) return;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        status($"Downloading the {model} speech model (one time only)…");
        var type = model switch
        {
            "small" => GgmlType.Small,
            "medium" => GgmlType.Medium,
            "turbo" => GgmlType.LargeV3Turbo,
            _ => GgmlType.Base,
        };
        var part = path + ".part";
        await using (var source = await WhisperGgmlDownloader.Default.GetGgmlModelAsync(type, cancellationToken: ct))
        await using (var file = File.Create(part))
        {
            await source.CopyToAsync(file, ct);
        }
        File.Move(part, path, overwrite: true);
    }

    /// <summary>Transcribes mic.wav and system.wav in <paramref name="folder"/> into one labeled transcript.</summary>
    public static async Task<string> TranscribeAsync(string folder, string myName, string model, string language,
        Action<string> status, Action<double> progress, CancellationToken ct)
    {
        await EnsureModelAsync(model, status, ct);

        var tracks = new List<(string Path, string Speaker, bool Mic)>();
        var sys = Path.Combine(folder, "system.wav");
        var mic = Path.Combine(folder, "mic.wav");
        if (File.Exists(mic)) tracks.Add((mic, string.IsNullOrWhiteSpace(myName) ? "Me" : myName.Trim(), true));
        if (File.Exists(sys)) tracks.Add((sys, "Others", false));
        if (tracks.Count == 0) throw new InvalidOperationException("The recording has no audio files.");

        status("Transcribing on this PC…");
        using var factory = WhisperFactory.FromPath(ModelPath(model));
        var lines = new List<Line>();
        for (int i = 0; i < tracks.Count; i++)
        {
            var (path, speaker, isMic) = tracks[i];
            var samples = Load16kMono(path);
            if (samples.Length == 0 || Rms(samples, 0, samples.Length) < 0.0008f) continue; // silent track

            int done = i;
            var builder = factory.CreateBuilder()
                .WithProgressHandler(p => progress((done + p / 100.0) / tracks.Count));
            builder = language is "" or "auto" ? builder.WithLanguageDetection() : builder.WithLanguage(language);
            using var processor = builder.Build();

            await foreach (var seg in processor.ProcessAsync(samples, ct))
            {
                var text = Clean(seg.Text);
                if (text.Length == 0) continue;
                // Whisper invents words in silence; keep only segments that actually contain sound.
                int from = (int)(seg.Start.TotalSeconds * 16000), to = (int)(seg.End.TotalSeconds * 16000);
                if (Rms(samples, from, to) < (isMic ? 0.004f : 0.002f)) continue;
                lines.Add(new Line(seg.Start, seg.End, speaker, text, isMic));
            }
        }
        progress(1);
        return Format(RemoveEcho(lines));
    }

    /// <summary>
    /// Without headphones, the microphone also hears the other people through the speakers. Drop mic lines
    /// that repeat what the computer audio said at the same time.
    /// </summary>
    private static List<Line> RemoveEcho(List<Line> lines)
    {
        var others = lines.Where(l => !l.FromMic).ToList();
        return lines.Where(l => !l.FromMic || !others.Any(o =>
                o.Start < l.End + TimeSpan.FromSeconds(1.5) && l.Start < o.End + TimeSpan.FromSeconds(1.5) &&
                Similarity(o.Text, l.Text) > 0.5))
            .OrderBy(l => l.Start)
            .ToList();
    }

    private static string Format(List<Line> lines)
    {
        if (lines.Count == 0) return "";
        var sb = new StringBuilder();
        Line? current = null;
        var text = new StringBuilder();
        foreach (var l in lines)
        {
            // Join consecutive lines from the same speaker into one paragraph.
            if (current is not null && current.Speaker == l.Speaker && l.Start - current.End < TimeSpan.FromSeconds(2))
            {
                text.Append(' ').Append(l.Text);
                current = current with { End = l.End };
                continue;
            }
            Flush();
            current = l;
            text.Clear().Append(l.Text);
        }
        Flush();
        return sb.ToString().TrimEnd();

        void Flush()
        {
            if (current is null) return;
            sb.Append('[').Append(current.Start.ToString(current.Start.TotalHours >= 1 ? @"h\:mm\:ss" : @"mm\:ss"))
              .Append("] ").Append(current.Speaker).Append(": ").AppendLine(text.ToString());
        }
    }

    private static string Clean(string text)
    {
        text = text.Trim();
        // Non-speech markers Whisper emits: [BLANK_AUDIO], (music), [Applause] …
        text = NonSpeech().Replace(text, "").Trim();
        return text.Trim('-', ' ');
    }

    private static double Similarity(string a, string b)
    {
        var wa = Words(a);
        var wb = Words(b);
        if (wa.Count == 0 || wb.Count == 0) return 0;
        return (double)wa.Intersect(wb).Count() / Math.Min(wa.Count, wb.Count);
    }

    private static HashSet<string> Words(string s) =>
        WordRegex().Matches(s.ToLowerInvariant()).Select(m => m.Value).Where(w => w.Length > 2).ToHashSet();

    /// <summary>Reads a WAV file as 16 kHz mono float samples, the format Whisper needs.</summary>
    private static float[] Load16kMono(string path)
    {
        using var reader = new WaveFileReader(path);
        if (reader.Length == 0) return [];
        ISampleProvider source = reader.ToSampleProvider();
        if (source.WaveFormat.Channels > 1) source = new MonoMix(source);
        if (source.WaveFormat.SampleRate != 16000) source = new WdlResamplingSampleProvider(source, 16000);

        var result = new List<float>((int)Math.Min(int.MaxValue / 2, reader.TotalTime.TotalSeconds * 16000 + 16000));
        var buffer = new float[16000];
        int read;
        while ((read = source.Read(buffer.AsSpan())) > 0) result.AddRange(buffer.AsSpan(0, read));
        return [.. result];
    }

    private static float Rms(float[] s, int from, int to)
    {
        from = Math.Clamp(from, 0, s.Length);
        to = Math.Clamp(to, from, s.Length);
        if (to <= from) return 0;
        double sum = 0;
        for (int i = from; i < to; i++) sum += s[i] * s[i];
        return (float)Math.Sqrt(sum / (to - from));
    }

    /// <summary>Averages any number of channels down to one.</summary>
    private sealed class MonoMix(ISampleProvider source) : ISampleProvider
    {
        private readonly int _channels = source.WaveFormat.Channels;
        private float[] _buffer = [];
        public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(source.WaveFormat.SampleRate, 1);

        public int Read(Span<float> buffer)
        {
            int needed = buffer.Length * _channels;
            if (_buffer.Length < needed) _buffer = new float[needed];
            int read = source.Read(_buffer.AsSpan(0, needed));
            int frames = read / _channels;
            for (int f = 0; f < frames; f++)
            {
                float sum = 0;
                for (int c = 0; c < _channels; c++) sum += _buffer[f * _channels + c];
                buffer[f] = sum / _channels;
            }
            return frames;
        }
    }

    [GeneratedRegex(@"\[[^\]]*\]|\([^)]*\)|\*[^*]*\*")]
    private static partial Regex NonSpeech();

    [GeneratedRegex(@"\p{L}+")]
    private static partial Regex WordRegex();
}
