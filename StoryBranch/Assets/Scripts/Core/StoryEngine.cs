using System;
using System.Collections.Generic;
using UnityEngine;

namespace StoryBranch
{
    public interface ILevelProvider
    {
        /// <summary>Nivel MCER del texto a mostrar ("B1" o "B2").</summary>
        string CurrentTextLevel { get; }
    }

    public class FeedbackInfo
    {
        public QuestionData Question;
        public int Chosen;
        public bool Correct;
        public bool MustReread;
        public bool ShowExplanation;
        public AnswerOutcome? FinalOutcome;
    }

    /// <summary>Motor de narrativa ramificada. No conoce la UI ni los sistemas de meta-juego:
    /// solo mueve el estado y publica eventos en <see cref="StoryEvents"/>.</summary>
    public class StoryEngine
    {
        public const int MaxAttempts = 2;
        const int MaxCutChain = 32;

        public StoryEvents Events { get; }
        public VariableStore Vars { get; } = new();
        public StoryStateMachine Machine { get; } = new();
        public EpisodeData Episode { get; private set; }
        public NodeData CurrentNode { get; private set; }
        public string CurrentLevel { get; private set; } = "B1";
        public FeedbackInfo LastFeedback { get; private set; }
        public StoryStateId State => Machine.Current.Id;

        /// <summary>True cuando una decisión quedó sin opciones disponibles (error de contenido).
        /// La UI ofrece volver al menú en lugar de bloquearse.</summary>
        public bool IsStuck { get; private set; }

        readonly ILevelProvider levelProvider;
        readonly Dictionary<string, AnswerOutcome> questionResults = new();
        readonly Dictionary<string, int> attempts = new();
        readonly Dictionary<string, int> choiceUses = new();

        public StoryEngine(StoryEvents events, ILevelProvider levelProvider = null)
        {
            Events = events ?? throw new ArgumentNullException(nameof(events));
            this.levelProvider = levelProvider;
            Vars.Changed += (n, b, a) => Events.RaiseVariableChanged(n, b, a);
        }

        // ───────────── API pública (la usan la UI, las pruebas y el simulador) ─────────────

        public void StartEpisode(EpisodeData episode)
        {
            Episode = episode ?? throw new ArgumentNullException(nameof(episode));
            Vars.Reset(episode.variables);
            ClearRunState();
            Events.RaiseEpisodeStarted(episode);
            GoTo(episode.startNode);
        }

        public void Continue() => Machine.Current.Continue(this);
        public void Answer(int option) => Machine.Current.Answer(this, option);
        public void Choose(ChoiceData choice) => Machine.Current.Choose(this, choice);

        public string CurrentText => CurrentNode?.GetText(CurrentLevel) ?? string.Empty;

        public QuestionData CurrentQuestion => Episode?.GetQuestion(CurrentNode?.questionId);

        public bool HasPendingQuestion =>
            CurrentQuestion != null && !questionResults.ContainsKey(CurrentQuestion.id);

        /// <summary>Intentos ya usados en la pregunta actual (0 si no se ha respondido).</summary>
        public int AttemptsOnCurrentQuestion =>
            CurrentQuestion != null && attempts.TryGetValue(CurrentQuestion.id, out var n) ? n : 0;

        public bool TryGetQuestionResult(string questionId, out AnswerOutcome outcome) =>
            questionResults.TryGetValue(questionId, out outcome);

        public List<ChoiceData> GetAvailableChoices()
        {
            var list = new List<ChoiceData>();
            if (CurrentNode == null || CurrentNode.type != NodeTypes.Decision) return list;
            foreach (var c in CurrentNode.choices)
                if (IsChoiceAvailable(c)) list.Add(c);
            return list;
        }

        public bool IsChoiceAvailable(ChoiceData c)
        {
            if (c == null) return false;
            if (c.maxUses > 0 && UsesOf(c) >= c.maxUses) return false;
            if (!ConditionEvaluator.All(c.conditions, Vars)) return false;
            if (string.IsNullOrEmpty(c.requiresQuestion) || c.questionGate == QuestionGates.Any) return true;
            // Una pregunta sin responder cuenta como no comprendida.
            bool understood = questionResults.TryGetValue(c.requiresQuestion, out var r) && r != AnswerOutcome.Failed;
            return c.questionGate == QuestionGates.Correct ? understood : !understood;
        }

        public int UsesOf(ChoiceData c) => choiceUses.TryGetValue(UseKey(c), out var n) ? n : 0;

        // ───────────── Transiciones internas (las invocan los estados) ─────────────

        internal void GoTo(string nodeId)
        {
            for (int guard = 0; guard < MaxCutChain; guard++)
            {
                var node = Episode.GetNode(nodeId);
                if (node == null)
                {
                    Debug.LogError($"[StoryBranch] Missing node «{nodeId}» in {Episode.id}");
                    IsStuck = true;
                    Machine.TransitionTo(this, IdleState.Instance);
                    return;
                }

                CurrentNode = node;
                CurrentLevel = ResolveLevel(node);
                LastFeedback = null;
                IsStuck = false;
                foreach (var effect in node.onEnter) Vars.Apply(effect);
                Events.RaiseNodeEntered(node);

                if (node.type != NodeTypes.Cut)
                {
                    Machine.TransitionTo(this, ReadingState.Instance);
                    return;
                }

                // Corte: se evalúa el estado, no un botón (doc 03, regla «Estado contra menú»).
                nodeId = EvaluateGates(node);
            }
            throw new InvalidOperationException("Cut chain too long: the content probably has a cycle of cut nodes.");
        }

        string EvaluateGates(NodeData cut)
        {
            foreach (var gate in cut.gates)
                if (ConditionEvaluator.All(gate.conditions, Vars)) return gate.next;
            return cut.next;
        }

        internal void AdvanceAfterReading()
        {
            switch (CurrentNode.type)
            {
                case NodeTypes.Decision:
                    if (GetAvailableChoices().Count == 0)
                    {
                        Debug.LogError($"[StoryBranch] {CurrentNode.id}: no available choices.");
                        if (!string.IsNullOrEmpty(CurrentNode.next))
                        {
                            GoTo(CurrentNode.next);
                            return;
                        }
                        IsStuck = true;
                    }
                    Machine.TransitionTo(this, ChoiceState.Instance);
                    break;
                case NodeTypes.Ending:
                    // Primero los observadores (galería, puntuación, logros); luego la pantalla final.
                    Events.RaiseEndingReached(Episode, Episode.GetEnding(CurrentNode.endingId));
                    Machine.TransitionTo(this, EndingState.Instance);
                    break;
                default:
                    GoTo(CurrentNode.next);
                    break;
            }
        }

        internal void ResolveAnswer(int option)
        {
            var q = CurrentQuestion;
            int attempt = (attempts.TryGetValue(q.id, out var a) ? a : 0) + 1;
            attempts[q.id] = attempt;
            bool correct = option == q.correct;

            var info = new FeedbackInfo { Question = q, Chosen = option, Correct = correct };
            if (correct)
            {
                info.FinalOutcome = attempt == 1 ? AnswerOutcome.FirstTry : AnswerOutcome.AfterReread;
                info.ShowExplanation = true;
            }
            else if (attempt < MaxAttempts)
            {
                info.MustReread = true; // doc 04 §3.3: primer fallo → relectura guiada
            }
            else
            {
                info.FinalOutcome = AnswerOutcome.Failed;
                info.ShowExplanation = true;
            }

            LastFeedback = info;
            if (info.FinalOutcome is AnswerOutcome outcome)
            {
                questionResults[q.id] = outcome;
                Events.RaiseQuestionAnswered(new QuestionResult(Episode.id, q, outcome));
            }
        }

        internal void ApplyChoice(ChoiceData choice)
        {
            if (choice == null || !CurrentNode.choices.Contains(choice) || !IsChoiceAvailable(choice))
            {
                Debug.LogWarning($"[StoryBranch] Choice not available: {choice?.id}");
                return;
            }

            choiceUses[UseKey(choice)] = UsesOf(choice) + 1;
            foreach (var effect in choice.effects) Vars.Apply(effect);
            Events.RaiseChoiceMade(CurrentNode, choice);

            if (choice.stay) Machine.TransitionTo(this, ChoiceState.Instance);
            else GoTo(choice.next);
        }

        string ResolveLevel(NodeData node)
        {
            string wanted = levelProvider?.CurrentTextLevel ?? "B1";
            return node.HasLevel(wanted) ? wanted : "B1";
        }

        string UseKey(ChoiceData c) => CurrentNode.id + ":" + c.id;

        void ClearRunState()
        {
            questionResults.Clear();
            attempts.Clear();
            choiceUses.Clear();
            LastFeedback = null;
            IsStuck = false;
        }

        // ───────────── Guardado (R15) ─────────────

        public SessionState Capture()
        {
            var s = new SessionState
            {
                episodeId = Episode.id,
                contentVersion = Episode.contentVersion,
                nodeId = CurrentNode.id,
                level = CurrentLevel,
                vars = Vars.Snapshot()
            };
            foreach (var kv in questionResults) s.questions.Add(new QuestionEntry { id = kv.Key, outcome = (int)kv.Value });
            foreach (var kv in attempts) s.attempts.Add(new CounterEntry { key = kv.Key, count = kv.Value });
            foreach (var kv in choiceUses) s.choiceUses.Add(new CounterEntry { key = kv.Key, count = kv.Value });
            return s;
        }

        /// <summary>Comprueba que una partida guardada siga siendo compatible con el contenido actual.</summary>
        public static bool IsCompatible(EpisodeData episode, SessionState s) =>
            episode != null && s != null &&
            s.episodeId == episode.id &&
            s.contentVersion == episode.contentVersion &&
            episode.GetNode(s.nodeId) is NodeData n && n.type != NodeTypes.Cut;

        public void Resume(EpisodeData episode, SessionState s)
        {
            if (!IsCompatible(episode, s))
                throw new InvalidOperationException("Saved session is not compatible with the current content.");

            Episode = episode;
            Vars.Reset(episode.variables);
            Vars.Restore(s.vars);
            ClearRunState();
            foreach (var q in s.questions) questionResults[q.id] = (AnswerOutcome)q.outcome;
            foreach (var a in s.attempts) attempts[a.key] = a.count;
            foreach (var c in s.choiceUses) choiceUses[c.key] = c.count;

            CurrentNode = episode.GetNode(s.nodeId);
            CurrentLevel = CurrentNode.HasLevel(s.level) ? s.level : "B1";
            Events.RaiseEpisodeStarted(episode);
            Machine.TransitionTo(this, ReadingState.Instance);
        }
    }
}
