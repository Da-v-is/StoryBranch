using System;

namespace StoryBranch
{
    public enum AnswerOutcome
    {
        FirstTry,
        AfterReread,
        Failed
    }

    public readonly struct QuestionResult
    {
        public readonly string EpisodeId;
        public readonly QuestionData Question;
        public readonly AnswerOutcome Outcome;

        public QuestionResult(string episodeId, QuestionData question, AnswerOutcome outcome)
        {
            EpisodeId = episodeId;
            Question = question;
            Outcome = outcome;
        }

        public bool Correct => Outcome != AnswerOutcome.Failed;
    }

    /// <summary>Bus de eventos (patrón Observer). El motor publica; finales, logros,
    /// puntuación, registro, modelo de dominio y UI se suscriben sin que el motor los conozca.</summary>
    public class StoryEvents
    {
        public event Action<EpisodeData> EpisodeStarted;
        public event Action<NodeData> NodeEntered;
        public event Action<NodeData, ChoiceData> ChoiceMade;
        public event Action<QuestionResult> QuestionAnswered;
        public event Action<string, float, float> VariableChanged;
        public event Action<EpisodeData, EndingData> EndingReached;
        public event Action<GlossaryEntry, int> WordLookedUp;
        public event Action<string> AchievementUnlocked;
        public event Action<StoryStateId> StateChanged;

        public void RaiseEpisodeStarted(EpisodeData e) => EpisodeStarted?.Invoke(e);
        public void RaiseNodeEntered(NodeData n) => NodeEntered?.Invoke(n);
        public void RaiseChoiceMade(NodeData n, ChoiceData c) => ChoiceMade?.Invoke(n, c);
        public void RaiseQuestionAnswered(QuestionResult r) => QuestionAnswered?.Invoke(r);
        public void RaiseVariableChanged(string name, float before, float after) => VariableChanged?.Invoke(name, before, after);
        public void RaiseEndingReached(EpisodeData e, EndingData end) => EndingReached?.Invoke(e, end);
        public void RaiseWordLookedUp(GlossaryEntry g, int cost) => WordLookedUp?.Invoke(g, cost);
        public void RaiseAchievementUnlocked(string id) => AchievementUnlocked?.Invoke(id);
        public void RaiseStateChanged(StoryStateId s) => StateChanged?.Invoke(s);
    }
}
