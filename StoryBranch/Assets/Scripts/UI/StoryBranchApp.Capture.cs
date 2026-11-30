using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace StoryBranch
{
    /// <summary>Recorrido automático para revisar la interfaz sin intervención:
    /// <c>StoryBranch.x86_64 -capturas /ruta/carpeta</c> guarda capturas de cada pantalla y cierra.
    /// Usa un guardado propio dentro de esa carpeta, así no toca la partida del jugador.</summary>
    public partial class StoryBranchApp
    {
        static string CaptureDirFromArgs()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-capturas");
            if (i < 0 || i + 1 >= args.Length) return null;
            Directory.CreateDirectory(args[i + 1]);
            return args[i + 1];
        }

        IEnumerator CaptureTour(string dir)
        {
            session.ResetProgress();
            session.Data.options.readAloud = true;
            int n = 0;
            IEnumerator Shot(string name, float wait = 0.6f)
            {
                yield return new WaitForSecondsRealtime(wait);
                ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"{++n:00}_{name}.png"));
                yield return new WaitForSecondsRealtime(0.4f);
            }

            var e = session.Engine;
            yield return Shot("menu");
            session.StartEpisode("e1");
            EnterStory();
            yield return Shot("reading");
            session.Signals.TryNotice(e.CurrentNode, "citizen");
            yield return Shot("signal");
            StartReadAloud();
            yield return Shot("read_aloud", 1.6f);
            StopReadAloud();
            e.Continue();
            yield return Shot("question");
            var q = e.CurrentQuestion;
            e.Answer((q.correct + 1) % q.options.Count);
            yield return Shot("not_quite");
            e.Continue();
            yield return Shot("reread");
            e.Continue();
            e.Answer(q.correct);
            yield return Shot("feedback");
            e.Continue();
            var entry = session.Glossary.Find("operating");
            if (entry != null) LookUp(entry, RenderStory);
            yield return Shot("glossary");
            e.Choose(e.GetAvailableChoices()[0]);
            ShowLog(EnterStory);
            yield return Shot("decision_log");
            ShowAchievements();
            yield return Shot("achievements");
            ShowGallery();
            yield return Shot("gallery");
            session.ResetProgress();
            Application.Quit();
        }
    }
}
