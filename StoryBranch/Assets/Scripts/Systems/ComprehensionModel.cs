using UnityEngine;

namespace StoryBranch
{
    /// <summary>Modelo de dominio de comprensión (R6) y dificultad dinámica (R7).
    /// Dominio por nivel con media móvil exponencial: 1 = acierto al primer intento,
    /// 0,5 = acierto tras releer, 0 = fallo.</summary>
    public class ComprehensionModel : ILevelProvider
    {
        public const float Rate = 0.3f;
        public const float PromoteThreshold = 0.7f;
        public const float DemoteThreshold = 0.4f;
        public const int MinAnswersToPromote = 3;
        public const float LowSupportThreshold = 0.4f;

        public MasteryData Data { get; private set; } = new();

        public void Bind(StoryEvents events) => events.QuestionAnswered += OnAnswered;

        public void Load(MasteryData data) => Data = data ?? new MasteryData();

        public string CurrentTextLevel => Data.textLevel;

        /// <summary>Con dominio bajo el juego ofrece más apoyo: el glosario cuesta la mitad.</summary>
        public bool NeedsSupport => MasteryOf(Data.textLevel) < LowSupportThreshold;

        public float MasteryOf(string level) => level == "B2" ? Data.b2 : Data.b1;

        void OnAnswered(QuestionResult r)
        {
            float score = r.Outcome switch
            {
                AnswerOutcome.FirstTry => 1f,
                AnswerOutcome.AfterReread => 0.5f,
                _ => 0f
            };

            if (r.Question.level == "B2")
            {
                Data.b2 += Rate * (score - Data.b2);
                Data.answeredB2++;
            }
            else
            {
                Data.b1 += Rate * (score - Data.b1);
                Data.answeredB1++;
            }

            UpdateTextLevel();
        }

        void UpdateTextLevel()
        {
            string before = Data.textLevel;
            if (Data.textLevel == "B1" && Data.b1 >= PromoteThreshold && Data.answeredB1 >= MinAnswersToPromote)
                Data.textLevel = "B2";
            else if (Data.textLevel == "B2" && Data.b2 < DemoteThreshold)
                Data.textLevel = "B1";

            if (before != Data.textLevel)
                Debug.Log($"[StoryBranch] Dificultad de texto: {before} → {Data.textLevel}");
        }
    }
}
