using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using Debug = UnityEngine.Debug;

namespace StoryBranch
{
    /// <summary>Lectura en voz alta (R9). Cada plataforma usa la voz del sistema; si no hay ninguna,
    /// el juego hace igualmente la lectura guiada con resaltado, sin audio.</summary>
    public interface ITextToSpeech
    {
        bool HasAudio { get; }
        string Name { get; }
        void Speak(string text, float rate);
        void Stop();
    }

    public static class SpeechFactory
    {
        public static ITextToSpeech Create()
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            return new WindowsSapiSpeech();
#elif UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
            return new CommandSpeech("say", "macOS say", (text, rate) => $"-r {Math.Round(180 * rate)} {CommandSpeech.Quote(text)}", null);
#elif UNITY_STANDALONE_LINUX || UNITY_EDITOR_LINUX
            if (CommandSpeech.InPath("spd-say"))
                return new CommandSpeech("spd-say", "Speech Dispatcher",
                    (text, rate) => $"-l en -r {Math.Round(Math.Clamp((rate - 1f) * 100f, -100f, 100f))} {CommandSpeech.Quote(text)}", "-C");
            return new SilentSpeech();
#else
            return new SilentSpeech();
#endif
        }
    }

    public class SilentSpeech : ITextToSpeech
    {
        public bool HasAudio => false;
        public string Name => "read-along only (no voice installed)";
        public void Speak(string text, float rate) { }
        public void Stop() { }
    }

    /// <summary>Voz mediante un comando del sistema (spd-say en Linux, say en macOS).</summary>
    public class CommandSpeech : ITextToSpeech
    {
        readonly string command;
        readonly Func<string, float, string> buildArgs;
        readonly string cancelArgs;
        Process current;

        public CommandSpeech(string command, string name, Func<string, float, string> buildArgs, string cancelArgs)
        {
            this.command = command;
            Name = name;
            this.buildArgs = buildArgs;
            this.cancelArgs = cancelArgs;
        }

        public bool HasAudio => true;
        public string Name { get; }

        public void Speak(string text, float rate)
        {
            Stop();
            current = Run(buildArgs(text, rate));
        }

        public void Stop()
        {
            try
            {
                if (current != null && !current.HasExited) current.Kill();
            }
            catch (Exception) { /* el proceso ya terminó */ }
            current = null;
            if (cancelArgs != null) Run(cancelArgs);
        }

        Process Run(string args)
        {
            try
            {
                return Process.Start(new ProcessStartInfo(command, args)
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                });
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[StoryBranch] TTS «{command}» failed: {ex.Message}");
                return null;
            }
        }

        /// <summary>Comillas al estilo de Process.Arguments: se escapan comillas y barras.</summary>
        public static string Quote(string text) =>
            "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ") + "\"";

        public static bool InPath(string exe)
        {
            var path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            foreach (var dir in path.Split(Path.PathSeparator))
                if (!string.IsNullOrEmpty(dir) && File.Exists(Path.Combine(dir, exe))) return true;
            return false;
        }
    }

    /// <summary>Windows: System.Speech vía PowerShell; el texto entra por stdin para evitar problemas de comillas.</summary>
    public class WindowsSapiSpeech : ITextToSpeech
    {
        Process current;
        public bool HasAudio => true;
        public string Name => "Windows Speech";

        public void Speak(string text, float rate)
        {
            Stop();
            int sapiRate = (int)Math.Round(Math.Clamp((rate - 1f) * 10f, -10f, 10f));
            try
            {
                current = Process.Start(new ProcessStartInfo("powershell",
                    "-NoProfile -Command \"Add-Type -AssemblyName System.Speech; " +
                    "$s = New-Object System.Speech.Synthesis.SpeechSynthesizer; " +
                    $"$s.Rate = {sapiRate}; $s.Speak([Console]::In.ReadToEnd())\"")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardInput = true
                });
                current?.StandardInput.Write(text);
                current?.StandardInput.Close();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[StoryBranch] Windows TTS failed: {ex.Message}");
            }
        }

        public void Stop()
        {
            try
            {
                if (current != null && !current.HasExited) current.Kill();
            }
            catch (Exception) { /* ya terminó */ }
            current = null;
        }
    }

    /// <summary>Calcula los tiempos de cada palabra para el resaltado sincronizado.
    /// Las voces del sistema no informan del progreso palabra a palabra desde un proceso externo,
    /// así que la sincronía se estima a partir de la velocidad (palabras por minuto) y las pausas.</summary>
    public static class ReadAlong
    {
        public const float WordsPerMinute = 165f;
        static readonly Regex Word = new(@"\S+", RegexOptions.Compiled);

        public readonly struct Cue
        {
            public readonly int Start;
            public readonly int Length;
            public readonly float Duration;

            public Cue(int start, int length, float duration)
            {
                Start = start;
                Length = length;
                Duration = duration;
            }
        }

        public static List<Cue> Build(string text, float rate)
        {
            var cues = new List<Cue>();
            if (string.IsNullOrEmpty(text)) return cues;
            float perWord = 60f / (WordsPerMinute * Math.Max(0.25f, rate));
            foreach (Match m in Word.Matches(text))
            {
                string w = m.Value;
                float d = perWord * (0.6f + 0.08f * Math.Min(w.Length, 12));
                char last = w[w.Length - 1];
                if (last is '.' or '!' or '?' or '»' or '"' or '”') d += 0.35f / rate;
                else if (last is ',' or ';' or ':' or '—') d += 0.15f / rate;
                cues.Add(new Cue(m.Index, m.Length, d));
            }
            return cues;
        }

        public static string Highlight(string text, int start, int length, string color) =>
            text.Substring(0, start) + $"<mark={color}>" + text.Substring(start, length) + "</mark>" + text.Substring(start + length);
    }
}
