using UnityEngine;

namespace StoryBranch
{
    public enum StoryStateId
    {
        Idle,
        Reading,
        Question,
        Feedback,
        Choice,
        Ending
    }

    /// <summary>Patrón State: cada estado decide qué acciones del jugador acepta.</summary>
    public abstract class StoryState
    {
        public abstract StoryStateId Id { get; }
        public virtual void Enter(StoryEngine engine) { }
        public virtual void Exit(StoryEngine engine) { }
        public virtual void Continue(StoryEngine engine) => Reject(nameof(Continue));
        public virtual void Answer(StoryEngine engine, int option) => Reject(nameof(Answer));
        public virtual void Choose(StoryEngine engine, ChoiceData choice) => Reject(nameof(Choose));

        protected void Reject(string action) =>
            Debug.LogWarning($"[StoryBranch] Acción «{action}» no válida en el estado {Id}");
    }

    public class StoryStateMachine
    {
        public StoryState Current { get; private set; } = IdleState.Instance;

        public void TransitionTo(StoryEngine engine, StoryState next)
        {
            Current.Exit(engine);
            Current = next;
            Current.Enter(engine);
            engine.Events.RaiseStateChanged(next.Id);
        }
    }

    public sealed class IdleState : StoryState
    {
        public static readonly IdleState Instance = new();
        public override StoryStateId Id => StoryStateId.Idle;
    }

    /// <summary>El jugador lee el texto de la escena (o lo relee tras un fallo).</summary>
    public sealed class ReadingState : StoryState
    {
        public static readonly ReadingState Instance = new();
        public override StoryStateId Id => StoryStateId.Reading;

        public override void Continue(StoryEngine engine)
        {
            if (engine.HasPendingQuestion) engine.Machine.TransitionTo(engine, QuestionState.Instance);
            else engine.AdvanceAfterReading();
        }
    }

    public sealed class QuestionState : StoryState
    {
        public static readonly QuestionState Instance = new();
        public override StoryStateId Id => StoryStateId.Question;

        public override void Answer(StoryEngine engine, int option)
        {
            engine.ResolveAnswer(option);
            engine.Machine.TransitionTo(engine, FeedbackState.Instance);
        }
    }

    /// <summary>Retroalimentación inmediata (R10). Tras el primer fallo vuelve a la lectura.</summary>
    public sealed class FeedbackState : StoryState
    {
        public static readonly FeedbackState Instance = new();
        public override StoryStateId Id => StoryStateId.Feedback;

        public override void Continue(StoryEngine engine)
        {
            if (engine.LastFeedback.MustReread) engine.Machine.TransitionTo(engine, ReadingState.Instance);
            else engine.AdvanceAfterReading();
        }
    }

    public sealed class ChoiceState : StoryState
    {
        public static readonly ChoiceState Instance = new();
        public override StoryStateId Id => StoryStateId.Choice;

        public override void Choose(StoryEngine engine, ChoiceData choice) => engine.ApplyChoice(choice);
    }

    public sealed class EndingState : StoryState
    {
        public static readonly EndingState Instance = new();
        public override StoryStateId Id => StoryStateId.Ending;
    }
}
