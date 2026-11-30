using System;
using System.Collections.Generic;

namespace StoryBranch
{
    public class AchievementDef
    {
        public string Id;
        public string Title;
        public string Description;
        public Func<AchievementContext, bool> Condition;
    }

    public class AchievementContext
    {
        public EpisodeData Episode;
        public EndingData LastEnding;
        public EndingCollection Endings;
        public GlossaryService Glossary;
        public HashSet<string> FirstTryThisRun;
        public HashSet<string> AnsweredThisRun;
        public SignalTracker Signals;
        public IReadOnlyList<EpisodeData> AllEpisodes;
    }

    /// <summary>Logros con condiciones compuestas (R12). Se evalúan al recibir eventos del bus.</summary>
    public class AchievementTracker
    {
        public HashSet<string> Unlocked { get; } = new();
        public List<AchievementDef> Definitions { get; } = new();

        readonly AchievementContext ctx;
        readonly StoryEvents events;

        public AchievementTracker(StoryEvents events, EndingCollection endings, GlossaryService glossary,
            SignalTracker signals, IReadOnlyList<EpisodeData> episodes)
        {
            this.events = events;
            ctx = new AchievementContext
            {
                Endings = endings,
                Glossary = glossary,
                FirstTryThisRun = new HashSet<string>(),
                AnsweredThisRun = new HashSet<string>(),
                Signals = signals,
                AllEpisodes = episodes
            };
            BuildDefinitions(episodes);

            events.EpisodeStarted += ep =>
            {
                ctx.Episode = ep;
                ctx.LastEnding = null;
            };
            events.QuestionAnswered += r =>
            {
                ctx.AnsweredThisRun.Add(r.Question.id);
                if (r.Outcome == AnswerOutcome.FirstTry) ctx.FirstTryThisRun.Add(r.Question.id);
                Evaluate();
            };
            events.EndingReached += (ep, end) =>
            {
                ctx.LastEnding = end;
                Evaluate();
            };
            signals.SignalFound += _ => Evaluate();
        }

        /// <summary>Al empezar una partida nueva (no al reanudar) se reinician los contadores del recorrido.</summary>
        public void ResetRun()
        {
            ctx.FirstTryThisRun.Clear();
            ctx.AnsweredThisRun.Clear();
        }

        public IEnumerable<string> FirstTryThisRun => ctx.FirstTryThisRun;
        public void RestoreRun(IEnumerable<string> firstTry, IEnumerable<string> answered)
        {
            ctx.FirstTryThisRun.UnionWith(firstTry);
            ctx.AnsweredThisRun.UnionWith(answered);
        }

        void BuildDefinitions(IReadOnlyList<EpisodeData> episodes)
        {
            Definitions.Add(new AchievementDef
            {
                Id = "primer_reflejo",
                Title = "First Reflection",
                Description = "Reach any ending.",
                Condition = c => c.Endings.Unlocked.Count > 0
            });
            Definitions.Add(new AchievementDef
            {
                Id = "primera_conexion",
                Title = "Something in the Background",
                Description = "Notice one of the hidden season signals.",
                Condition = c => c.Signals.Found.Count > 0
            });
            Definitions.Add(new AchievementDef
            {
                Id = "detective_temporada",
                Title = "Season Detective",
                Description = $"Notice all {SignalTracker.TotalSignals} hidden signals that connect the episodes.",
                Condition = c => c.Signals.Found.Count >= SignalTracker.TotalSignals
            });

            foreach (var ep in episodes)
            {
                foreach (var end in ep.endings)
                    Definitions.Add(new AchievementDef
                    {
                        Id = "final_" + end.id,
                        Title = $"\u201C{end.title}\u201D",
                        Description = $"Reach the {ToneName(end.tone)} ending of \u201C{ep.title}\u201D.",
                        Condition = c => c.Endings.Unlocked.Contains(end.id)
                    });

                // Compuesto: todos los finales de una historia.
                Definitions.Add(new AchievementDef
                {
                    Id = "todos_" + ep.id,
                    Title = $"Every Side of \u201C{ep.title}\u201D",
                    Description = "Unlock every ending of the story.",
                    Condition = c => c.Endings.HasAll(ep)
                });

                // Compuesto: llegar a un final con todas las preguntas del recorrido al primer intento.
                // Cada ruta ve preguntas distintas (escenas condicionales, epílogos), así que cuenta el recorrido.
                Definitions.Add(new AchievementDef
                {
                    Id = "lectura_" + ep.id,
                    Title = $"Clean Reading: \u201C{ep.title}\u201D",
                    Description = "Reach an ending having answered every question on your path on the first try.",
                    Condition = c => c.LastEnding != null && ep.endings.Contains(c.LastEnding)
                        && c.AnsweredThisRun.Count > 0 && c.AnsweredThisRun.IsSubsetOf(c.FirstTryThisRun)
                });

                // Compuesto: mejor final (agridulce) sin consultar el glosario.
                var best = ep.endings.Find(e => e.tone == "agridulce");
                if (best != null)
                    Definitions.Add(new AchievementDef
                    {
                        Id = "sin_diccionario_" + ep.id,
                        Title = $"No Dictionary: \u201C{ep.title}\u201D",
                        Description = $"Reach \u201C{best.title}\u201D without looking up a single word.",
                        Condition = c => c.LastEnding?.id == best.id && c.Glossary.RunLookups == 0
                    });
            }
        }

        void Evaluate()
        {
            foreach (var def in Definitions)
            {
                if (Unlocked.Contains(def.Id) || !def.Condition(ctx)) continue;
                Unlocked.Add(def.Id);
                events.RaiseAchievementUnlocked(def.Id);
            }
        }

        public AchievementDef Get(string id) => Definitions.Find(d => d.Id == id);

        public static string ToneName(string tone) => tone switch
        {
            "agridulce" => "bittersweet",
            "trampa" => "trap",
            "negro" => "dark",
            _ => tone
        };
    }
}
