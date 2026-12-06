using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

namespace StoryBranch
{
    /// <summary>Interfaz construida por código: menús (R14), lectura, preguntas, retroalimentación con cita (R10),
    /// lectura en voz alta (R9), finales, galería, logros con panel MCER, registro y glosario.
    /// Una sola plantilla de pantalla: cabecera, cuerpo desplazable y columna de botones.</summary>
    public partial class StoryBranchApp : MonoBehaviour
    {
        static readonly Color Background = new(.06f, .105f, .09f);
        static readonly Color PanelColor = new(.055f, .125f, .105f, .86f);
        static readonly Color ButtonColor = new(.12f, .24f, .195f, .90f);
        static readonly Color ButtonSelected = new(.23f, .37f, .30f, .95f);
        const string Accent = "#F2B494";
        const string Muted = "#DAE3CF";
        const string Good = "#BCE8B2";
        const string Bad = "#FFC0AB";
        const string MarkFragment = "#F2B49440";
        const string MarkReading = "#79B29B67";

        GameSession session;
        ITextToSpeech speech;
        TextMeshProUGUI headerText;
        TextMeshProUGUI bodyText;
        ScrollRect bodyScroll;
        RectTransform buttonColumn;
        TextMeshProUGUI toastText;
        GameObject toastPanel;
        TextMeshProUGUI scrollHint;
        RectTransform bodyViewport;
        float toastUntil;
        Action backAction;
        bool inStory;
        string wordPopup;
        string pendingPopup;
        Coroutine readAlong;
        string lastChoiceNode;
        int lastChoiceIndex;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void EnsureInstance()
        {
            if (FindAnyObjectByType<StoryBranchApp>() == null)
                new GameObject("StoryBranchApp").AddComponent<StoryBranchApp>();
        }

        void Awake()
        {
            string captureDir = CaptureDirFromArgs();
            ISaveStore store = captureDir != null
                ? new JsonFileSaveStore(System.IO.Path.Combine(captureDir, "test-save.json"))
                : new JsonFileSaveStore(System.IO.Path.Combine(Application.persistentDataPath, "background-preview-save.json"));
            session = new GameSession(StoryRepository.LoadAll(), store);
            speech = SpeechFactory.Create();
            session.Events.StateChanged += _ => { if (inStory) RenderStory(); };
            session.Events.AchievementUnlocked += id => Toast($"Achievement unlocked: {session.Achievements.Get(id)?.Title}");
            session.Signals.SignalFound += _ => Toast($"You noticed something in the background ({session.Signals.Found.Count}/{SignalTracker.TotalSignals}).");
            BuildLayout();
            ShowMainMenu();
            if (captureDir != null) StartCoroutine(CaptureTour(captureDir));
        }

        void OnDestroy() => speech?.Stop();

        // ───────────────────────── Menús ─────────────────────────

        void ShowMainMenu()
        {
            LeaveStory();
            pauseScene = null;
            var buttons = new List<(string, Action)>();
            if (session.CanContinue) buttons.Add(("Continue", () => { ResetInterfaceRun(); session.ContinueSaved(); EnterStory(); }));
            buttons.Add(("Choose a story", ShowEpisodeSelect));
            buttons.Add(("Endings gallery", ShowGallery));
            buttons.Add(("Achievements & CEFR progress", ShowAchievements));
            buttons.Add(("Options", ShowOptions));
            buttons.Add(("Quit", () => Application.Quit()));

            Render("<size=140%><b>StoryBranch</b></size>  ·  <color=" + Accent + ">REFLECTIONS</color>",
                "Three stories in Los Angeles, 2030–2032. What you understand when you read changes what you can decide.\n\n" +
                $"<color={Muted}>Keyboard: arrows or Tab + Enter · Esc opens the menu · PgUp/PgDn to scroll\n" +
                "Gamepad: D-pad/stick + A · Menu opens the menu · B goes back · right stick to scroll\n" +
                "Mouse: select the menu icon or click a glossary word to open its entry.</color>",
                buttons, null);
        }

        void ShowEpisodeSelect()
        {
            LeaveStory();
            var buttons = session.Episodes
                .Select(ep => ($"{ep.title}  <size=70%><color={Muted}>{ep.subtitle}</color></size>",
                    (Action)(() => ConfirmNewStory(ep))))
                .ToList();
            buttons.Add(("Back", ShowMainMenu));
            string body = session.Episodes.Count == 0
                ? "No stories found in Resources/Historias."
                : "Choose an episode. Each one stands alone and has three endings.";
            Render("Choose a story", body, buttons, ShowMainMenu);
        }

        void ConfirmNewStory(EpisodeData ep)
        {
            void Begin()
            {
                ResetInterfaceRun();
                session.StartEpisode(ep.id);
                EnterStory();
            }

            if (!session.Data.hasCurrent)
            {
                Begin();
                return;
            }
            Render("Start a new story?", "You have a story in progress. Starting a new one will replace it.",
                new() { ("No, go back", ShowEpisodeSelect), ("Yes, start", Begin) }, ShowEpisodeSelect);
        }

        void ShowGallery()
        {
            LeaveStory();
            var sb = new StringBuilder();
            foreach (var ep in session.Episodes)
            {
                sb.AppendLine($"<b>{ep.title}</b>");
                foreach (var end in ep.endings)
                {
                    string tone = AchievementTracker.ToneName(end.tone);
                    sb.AppendLine(session.Endings.Unlocked.Contains(end.id)
                        ? $"  <color={Accent}>[unlocked]</color> “{end.title}” <color={Muted}>({tone})</color>\n    {end.summary}"
                        : $"  <color={Muted}>[locked] ??? ({tone})</color>");
                }
                if (session.Score.Best.TryGetValue(ep.id, out var best))
                    sb.AppendLine($"  <color={Muted}>Best balance: {best:0.##}</color>");
                sb.AppendLine();
            }
            Render("Endings gallery", sb.ToString(), new() { ("Back", ShowMainMenu) }, ShowMainMenu);
        }

        void ShowAchievements()
        {
            LeaveStory();
            var m = session.Comprehension.Data;
            var sb = new StringBuilder();
            sb.AppendLine("<b>CEFR reading comprehension</b>");
            sb.AppendLine($"B1  {Bar(m.b1)}  {m.b1:P0}  <color={Muted}>({m.answeredB1} questions)</color>");
            sb.AppendLine($"B2  {Bar(m.b2)}  {m.b2:P0}  <color={Muted}>({m.answeredB2} questions)</color>");
            sb.AppendLine($"Current text level: <color={Accent}>{m.textLevel}</color> · Reading points: {session.Glossary.Points}" +
                          $" · Hidden signals: {session.Signals.Found.Count}/{SignalTracker.TotalSignals}");
            sb.AppendLine();
            sb.AppendLine("<b>Achievements</b>");
            foreach (var a in session.Achievements.Definitions)
                sb.AppendLine(session.Achievements.Unlocked.Contains(a.Id)
                    ? $"<color={Accent}>[done]</color> {a.Title} <color={Muted}>— {a.Description}</color>"
                    : $"<color={Muted}>[    ] {a.Title} — {a.Description}</color>");
            Render("Achievements", sb.ToString(), new() { ("Back", ShowMainMenu) }, ShowMainMenu);
        }

        void ShowOptions()
        {
            LeaveStory();
            var o = session.Data.options;
            var buttons = new List<(string, Action)>
            {
                ($"Read aloud: {(o.readAloud ? "on" : "off")}", () => { o.readAloud = !o.readAloud; SaveAndShowOptions(); }),
                ($"Reading speed: {o.speechRate:0.00}×", () => { o.speechRate = o.speechRate >= 1.5f ? 0.75f : o.speechRate + 0.25f; SaveAndShowOptions(); }),
                ($"Text size: {o.textSize:0}", () => { o.textSize = o.textSize >= 38 ? 24 : o.textSize + 4; ApplyTextSize(); SaveAndShowOptions(); }),
                ("Erase all progress", ConfirmReset),
                ("Back", ShowMainMenu)
            };
            Render("Options",
                $"Voice: {speech.Name}.\nThe highlight follows an estimated reading pace.\n\n<color={Muted}>Save file: {Application.persistentDataPath}</color>",
                buttons, ShowMainMenu);
        }

        void SaveAndShowOptions()
        {
            session.Save();
            int selected = SelectedButtonIndex();
            ShowOptions();
            SelectButton(selected);
        }

        void ConfirmReset()
        {
            Render("Erase all progress?", "You will lose the current story, endings, achievements and your reading profile.",
                new()
                {
                    ("No, go back", ShowOptions),
                    ("Yes, erase", () => { session.ResetProgress(); Toast("Progress erased."); ShowMainMenu(); })
                }, ShowOptions);
        }

        static string Bar(float v)
        {
            int filled = Mathf.RoundToInt(Mathf.Clamp01(v) * 10);
            return $"<color={Accent}>{new string('█', filled)}</color><color=#333A44>{new string('█', 10 - filled)}</color>";
        }

        // ───────────────────────── Historia ─────────────────────────

        void EnterStory()
        {
            inStory = true;
            RenderStory();
        }

        void LeaveStory()
        {
            inStory = false;
            StopReadAloud();
        }

        void RenderStory()
        {
            StopReadAloud();
            var e = session.Engine;
            UpdateEpisodeStatus();
            if (e.State != StoryStateId.Question) markedAnswer = -1;
            wordPopup = pendingPopup;
            pendingPopup = null;

            if (e.IsStuck || e.State == StoryStateId.Idle)
            {
                Render(e.Episode != null && e.CurrentNode != null ? Header() : "StoryBranch",
                    "This scene has no way forward. It is a content error: run StoryBranch ▸ Validar historias.",
                    new() { ("Main menu", ShowMainMenu) }, ShowMainMenu);
                return;
            }

            switch (e.State)
            {
                case StoryStateId.Reading:
                {
                    var buttons = ScriptPending
                        ? new List<(string, Action)> { ("Next  ›", NextScriptLine), ("Skip dialogue", ShowWholeScript) }
                        : new List<(string, Action)> { (e.HasPendingQuestion ? "Continue to the question" : "Continue", e.Continue) };
                    Render("", StoryBody(), buttons, PauseMenu, cinematic: true, sceneNode: e.CurrentNode.id);
                    if (ScriptPending)
                    {
                        // La línea nueva queda a la vista, al final del guion.
                        Canvas.ForceUpdateCanvases();
                        bodyScroll.verticalNormalizedPosition = 0f;
                    }
                    break;
                }

                case StoryStateId.Question:
                {
                    var q = e.CurrentQuestion;
                    var buttons = q.options.Select((opt, i) => (AnswerLabel(opt, i), (Action)(() => MarkAnswer(i)))).ToList();
                    string attempt = e.AttemptsOnCurrentQuestion > 0 ? " · Last try" : "";
                    Render("", $"<size=76%><color={Accent}>READING QUESTION  /  {q.level}{attempt}</color></size>\n<b>{q.prompt}</b>",
                        buttons, PauseMenu, cinematic: true, sceneNode: e.CurrentNode.id);
                    break;
                }

                case StoryStateId.Feedback:
                    Render("", FeedbackBody(e.LastFeedback),
                        new() { (e.LastFeedback.MustReread ? "Reread the scene" : "Continue", e.Continue) }, PauseMenu, cinematic: true, sceneNode: e.CurrentNode.id);
                    break;

                case StoryStateId.Choice:
                {
                    var available = e.GetAvailableChoices();
                    var buttons = available.Select(c =>
                    {
                        string label = c.maxUses > 1 ? $"{c.text} <color={Muted}>({e.UsesOf(c)}/{c.maxUses})</color>" : c.text;
                        return (label, (Action)(() =>
                        {
                            lastChoiceNode = e.CurrentNode.id;
                            lastChoiceIndex = available.IndexOf(c);
                            e.Choose(c);
                        }));
                    }).ToList();
                    Render("", $"<size=76%><color={Accent}>YOUR DECISION</color></size>\n{StoryBody()}", buttons, PauseMenu, cinematic: true, sceneNode: e.CurrentNode.id);
                    // Tras una opción repetible, el foco se queda donde estaba.
                    if (lastChoiceNode == e.CurrentNode.id) SelectButton(lastChoiceIndex);
                    break;
                }

                case StoryStateId.Ending:
                    RenderEnding();
                    break;
            }
            ApplyScriptStaging();
        }

        string Header() => $"<b>{session.Engine.Episode.title}</b>";

        /// <summary>Texto de la escena. En la relectura con apoyo (dominio bajo, R6) se resalta el pasaje relevante.</summary>
        string StoryBody()
        {
            var e = session.Engine;
            string body = e.CurrentText;
            bool rereading = e.State == StoryStateId.Reading && e.HasPendingQuestion && e.AttemptsOnCurrentQuestion > 0;
            if (!rereading && CurrentScript().Count > 0) body = ScriptTranscript();
            if (rereading)
            {
                if (session.Comprehension.NeedsSupport)
                    body = MarkFragmentIn(body, e.CurrentQuestion.GetFragment(e.CurrentLevel));
                body = $"<color={Muted}>Reread with the question in mind: <i>{e.CurrentQuestion.prompt}</i></color>\n\n" + body;
            }
            if (!string.IsNullOrEmpty(wordPopup)) body += $"\n\n<color={Accent}>{wordPopup}</color>";
            return body;
        }

        static string MarkFragmentIn(string text, string fragment)
        {
            if (string.IsNullOrEmpty(fragment)) return text;
            int i = text.IndexOf(fragment, StringComparison.Ordinal);
            return i < 0 ? text : ReadAlong.Highlight(text, i, fragment.Length, MarkFragment);
        }

        string FeedbackBody(FeedbackInfo f)
        {
            var e = session.Engine;
            var q = f.Question;
            var sb = new StringBuilder();
            if (f.Correct) sb.AppendLine($"<color={Good}><b>Correct.</b></color>");
            else if (f.MustReread) sb.AppendLine($"<color={Accent}><b>Not quite.</b></color> Read the scene again with the question in mind:\n\n<i>{q.prompt}</i>");
            else sb.AppendLine($"<color={Bad}><b>Incorrect.</b></color> The answer was {(char)('A' + q.correct)}) {q.options[q.correct]}");

            sb.AppendLine($"<size=82%><color={Muted}>Your answer · {(char)('A' + f.Chosen)}</color></size> {q.options[f.Chosen]}");
            if (f.Correct)
                sb.AppendLine($"<size=80%><color={Good}>+{(f.FinalOutcome == AnswerOutcome.FirstTry ? GlossaryService.PointsFirstTry : GlossaryService.PointsAfterReread)} reading points</color></size>");
            if (f.ShowExplanation)
            {
                sb.AppendLine();
                sb.AppendLine(q.explanation);
                string fragment = q.GetFragment(e.CurrentLevel);
                if (!string.IsNullOrEmpty(fragment))
                {
                    // R10: el pasaje exacto de la escena, resaltado en su contexto.
                    sb.AppendLine($"\n<color={Muted}>Where the text says it:</color>");
                    sb.AppendLine($"<size=90%>{MarkFragmentIn(e.CurrentText, fragment)}</size>");
                }
            }
            return sb.ToString();
        }

        void RenderEnding()
        {
            var e = session.Engine;
            var end = e.Episode.GetEnding(e.CurrentNode.endingId);
            string body = e.CurrentText +
                          $"\n\n<color={Accent}>{Capitalize(AchievementTracker.ToneName(end?.tone))} ending: “{end?.title}”</color>" +
                          $"\n<color={Muted}>{e.Episode.score.label}: {session.Score.LastScore:0.##}</color>";
            inStory = false;
            Render("", body, new()
            {
                ("See your decision log", () => ShowLog(RenderEnding)),
                ("Endings gallery", ShowGallery),
                ("Main menu", ShowMainMenu)
            }, ShowMainMenu, cinematic: true, sceneNode: e.CurrentNode.id);
        }

        static string Capitalize(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);

        void PauseMenu()
        {
            if (inStory)
            {
                pauseScene = displayedNode;
                pausedBodyScroll = bodyScroll.verticalNormalizedPosition;
                pausedChoiceScroll = choicesScroll.verticalNormalizedPosition;
                pausedButton = EventSystem.current.currentSelectedGameObject == confirmAnswer.gameObject ? -1 : SelectedButtonIndex();
            }
            LeaveStory();
            Render("StoryBranch <size=55%><color=" + Accent + "> /  REFLECTIONS</color></size>",
                $"<size=130%><b>{session.Engine.Episode.title}</b></size>\n" +
                $"<color={Muted}>{session.Engine.CurrentNode.heading}</color>\n\nYour progress is saved automatically.",
                new()
                {
                    ("Resume", ResumeFromMenu),
                    ("Episode status", ShowEpisodeStatus),
                    ("Glossary", ShowGlossary),
                    ("Decision log", () => ShowLog(PauseMenu)),
                    ("Main menu", ShowMainMenu)
                }, ResumeFromMenu);
        }

        void ResumeFromMenu()
        {
            pauseScene = null;
            EnterStory();
            Canvas.ForceUpdateCanvases();
            bodyScroll.verticalNormalizedPosition = pausedBodyScroll;
            choicesScroll.verticalNormalizedPosition = pausedChoiceScroll;
            if (pausedButton < 0 && confirmAnswer.interactable && confirmAnswer.gameObject.activeSelf)
                EventSystem.current.SetSelectedGameObject(confirmAnswer.gameObject);
            else
                SelectButton(pausedButton);
        }

        void ShowLog(Action back)
        {
            LeaveStory();
            var sb = new StringBuilder();
            if (session.Log.Entries.Count == 0) sb.AppendLine("No decisions yet.");
            foreach (var entry in session.Log.Entries)
            {
                string icon = entry.isQuestion ? "Reading:" : "→";
                sb.AppendLine($"<color={Muted}>{entry.nodeId} {entry.heading}</color>\n{icon} {entry.text}\n<size=85%><color={Accent}>{entry.detail}</color></size>\n");
            }
            Render("Decision log", sb.ToString(), new() { ("Back", back) }, back);
        }

        void ShowGlossary()
        {
            LeaveStory();
            wordPopup = pendingPopup;
            pendingPopup = null;
            var entries = session.Glossary.EntriesInCurrentText();
            var buttons = entries.Select(g => ($"{g.word}  <color={Muted}>({session.Glossary.CostOf(g)} pts)</color>",
                (Action)(() => LookUp(g, ShowGlossary)))).ToList();
            Action back = pauseScene != null ? PauseMenu : EnterStory;
            buttons.Add((pauseScene != null ? "Back to menu" : "Back to the story", back));
            string body = entries.Count == 0
                ? "There are no glossary words in this scene."
                : $"Looking up a word costs reading points. You have {session.Glossary.Points}." +
                  (session.Comprehension.NeedsSupport ? $"\n<color={Muted}>Extra support is on: lookups cost half.</color>" : "") +
                  (string.IsNullOrEmpty(wordPopup) ? "" : $"\n\n<color={Accent}>{wordPopup}</color>");
            Render("Glossary", body, buttons, back);
        }

        void LookUp(GlossaryEntry g, Action rerender)
        {
            int selected = SelectedButtonIndex();
            pendingPopup = session.Glossary.TryLookUp(g, out int cost)
                ? $"<b>{g.word}</b> ({g.level}): {g.definition}  <color={Muted}>ES: {g.translation}</color>  <size=80%>−{cost} pts</size>"
                : $"You don't have enough points to look up “{g.word}” ({cost} pts).";
            session.Save();
            rerender();
            SelectButton(selected);
        }

        // ───────────────────────── Lectura en voz alta (R9) ─────────────────────────

        void StartReadAloud()
        {
            StopReadAloud();
            readAlong = StartCoroutine(ReadAloudRoutine(session.Engine.CurrentText, session.Data.options.speechRate));
            if (readAloudButton.gameObject.activeSelf) SetReadAloudLabel("Stop audio");
        }

        IEnumerator ReadAloudRoutine(string text, float rate)
        {
            speech.Speak(text, rate);
            foreach (var cue in ReadAlong.Build(text, rate))
            {
                bodyText.text = ReadAlong.Highlight(text, cue.Start, cue.Length, MarkReading);
                yield return new WaitForSecondsRealtime(cue.Duration);
            }
            readAlong = null;
            SetReadAloudLabel("Read aloud");
            bodyText.text = StoryBody();
        }

        void StopReadAloud()
        {
            if (readAlong == null) return;
            StopCoroutine(readAlong);
            readAlong = null;
            speech.Stop();
            SetReadAloudLabel("Read aloud");
        }

        // ───────────────────────── Plantilla de pantalla ─────────────────────────

        void Render(string header, string body, List<(string label, Action action)> buttons, Action back, bool cinematic = false, string sceneNode = null)
        {
            bool question = cinematic && session.Engine.State == StoryStateId.Question;
            SetSceneNode(sceneNode ?? pauseScene, cinematic);
            LayoutScreen(cinematic, question, buttons.Count);
            bodyScroll.StopMovement();
            choicesScroll.StopMovement();
            headerText.text = header;
            bodyText.text = body;
            bodyScroll.verticalNormalizedPosition = 1f;
            backAction = back;
            Canvas.ForceUpdateCanvases();

            for (int i = buttonColumn.childCount - 1; i >= 0; i--)
            {
                var child = buttonColumn.GetChild(i);
                child.SetParent(null);
                Destroy(child.gameObject);
            }
            foreach (var (label, action) in buttons) CreateButton(buttonColumn, label, action);
            if (cinematic && !question && buttons.Count == 1)
                StylePrimary(buttonColumn.GetChild(0).GetComponent<Button>());
            Canvas.ForceUpdateCanvases();
            choicesScroll.verticalNormalizedPosition = 1f;
            trackedChoice = null;
            if (question) RefreshAnswerButtons();
            ConnectNavigation();
            SelectButton(0);
        }

        int SelectedButtonIndex()
        {
            var selected = EventSystem.current.currentSelectedGameObject;
            if (selected == null || selected.transform.parent != buttonColumn) return 0;
            return selected.transform.GetSiblingIndex();
        }

        void SelectButton(int index)
        {
            if (buttonColumn.childCount == 0)
            {
                EventSystem.current.SetSelectedGameObject(null);
                return;
            }
            index = Mathf.Clamp(index, 0, buttonColumn.childCount - 1);
            EventSystem.current.SetSelectedGameObject(buttonColumn.GetChild(index).gameObject);
        }

        void BuildLayout()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform);
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var root = Panel(canvasGo.transform, "Background", Background);
            Stretch(root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            BuildSceneFrame(root);
            BuildGlassFrame(root);

            headerText = Label(root, "Header", 52);
            Stretch(headerText.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(60, -110), new Vector2(-60, -30));
            headerText.alignment = TextAlignmentOptions.Left;

            var bodyPanel = Panel(root, "Body", PanelColor);
            storyBodyPanel = bodyPanel;
            Stretch(bodyPanel, new Vector2(0, 0), new Vector2(0.62f, 1), new Vector2(60, 110), new Vector2(-20, -130));
            bodyScroll = bodyPanel.gameObject.AddComponent<ScrollRect>();
            bodyScroll.horizontal = false;
            bodyScroll.scrollSensitivity = 30;
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
            viewport.SetParent(bodyPanel, false);
            Stretch(viewport, Vector2.zero, Vector2.one, new Vector2(40, 30), new Vector2(-40, -30));
            bodyViewport = viewport;
            bodyText = Label(viewport, "Text", session.Data.options.textSize);
            bodyText.rectTransform.anchorMin = new Vector2(0, 1);
            bodyText.rectTransform.anchorMax = new Vector2(1, 1);
            bodyText.rectTransform.pivot = new Vector2(0.5f, 1);
            bodyText.rectTransform.offsetMin = Vector2.zero;
            bodyText.rectTransform.offsetMax = Vector2.zero;
            bodyText.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            bodyText.lineSpacing = 8;
            bodyText.paragraphSpacing = 4;
            bodyScroll.viewport = viewport;
            bodyScroll.content = bodyText.rectTransform;

            choicesViewport = Panel(root, "Choice viewport", new Color(0, 0, 0, 0));
            choicesViewport.gameObject.AddComponent<RectMask2D>();
            choicesScroll = choicesViewport.gameObject.AddComponent<ScrollRect>();
            choicesScroll.viewport = choicesViewport;
            choicesScroll.horizontal = false;
            choicesScroll.movementType = ScrollRect.MovementType.Clamped;
            choicesScroll.scrollSensitivity = 32;
            buttonColumn = new GameObject("Buttons", typeof(RectTransform)).GetComponent<RectTransform>();
            buttonColumn.SetParent(choicesViewport, false);
            buttonColumn.pivot = new Vector2(.5f, 1);
            Stretch(buttonColumn, new Vector2(0, 1), Vector2.one, Vector2.zero, Vector2.zero);
            buttonColumn.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            choicesScroll.content = buttonColumn;
            var layout = buttonColumn.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 8;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childAlignment = TextAnchor.UpperCenter;

            BuildSceneActions(root);

            var toast = Panel(root, "Toast", new Color(.08f, .17f, .14f, .87f));
            Stretch(toast, new Vector2(.66f, 0), new Vector2(1, 0), new Vector2(8, 125), new Vector2(-44, 208));
            toastPanel = toast.gameObject;
            toast.GetComponent<Image>().raycastTarget = false;
            toastText = Label(toast, "Text", 24);
            Stretch(toastText.rectTransform, Vector2.zero, Vector2.one, new Vector2(20, 8), new Vector2(-20, -8));
            toastText.alignment = TextAlignmentOptions.Left;
            toastText.color = new Color(0.95f, 0.75f, 0.45f);
            toastText.text = string.Empty;
            toastPanel.SetActive(false);

            scrollHint = Label(bodyPanel, "ScrollHint", 20);
            Stretch(scrollHint.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(40, 2), new Vector2(-40, 30));
            scrollHint.alignment = TextAlignmentOptions.Right;
            scrollHint.text = $"<color={Muted}>More below · mouse wheel, PgDn or right stick</color>";
            scrollHint.gameObject.SetActive(false);
            scrollHint.raycastTarget = false;
        }

        void ApplyTextSize() => bodyText.fontSize = session.Data.options.textSize;

        Button CreateButton(Transform parent, string label, Action onClick, float width = -1)
        {
            var go = new GameObject("Button", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement), typeof(StoryFocusRing));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = Color.white;
            go.GetComponent<StoryFocusRing>().Build();

            var button = go.GetComponent<Button>();
            var colors = button.colors;
            colors.normalColor = ButtonColor;
            colors.highlightedColor = Color.Lerp(ButtonColor, ButtonSelected, 0.45f);
            colors.selectedColor = ButtonSelected;
            colors.pressedColor = new Color(.30f, .43f, .35f, .95f);
            colors.disabledColor = new Color(.08f, .17f, .14f, .72f);
            button.colors = colors;
            button.onClick.AddListener(() => onClick());

            var text = Label(go.transform, "Label", parent == buttonColumn && confirmAnswer != null && confirmAnswer.gameObject.activeSelf ? 25 : 27);
            Stretch(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(20, 8), new Vector2(-20, -8));
            text.text = label;
            text.alignment = TextAlignmentOptions.Left;
            text.raycastTarget = false;

            var le = go.GetComponent<LayoutElement>();
            if (width > 0) le.preferredWidth = width;
            var availableWidth = width > 0 ? width : ((RectTransform)parent).rect.width;
            le.minHeight = Mathf.Max(60, text.GetPreferredValues(label, Mathf.Max(240, availableWidth - 46), 0).y + 20);
            return button;
        }

        static RectTransform Panel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        static TextMeshProUGUI Label(Transform parent, string name, float size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.fontSize = size;
            t.color = new Color(0.92f, 0.92f, 0.90f);
            t.textWrappingMode = TextWrappingModes.Normal;
            t.richText = true;
            return t;
        }

        static void Stretch(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        void Toast(string message)
        {
            toastText.text = message;
            toastPanel.SetActive(true);
            toastUntil = Time.unscaledTime + 3.5f;
        }

        // ───────────────────────── Entrada ─────────────────────────

        void Update()
        {
            if (toastPanel.activeSelf && Time.unscaledTime > toastUntil) toastPanel.SetActive(false);
            TickSceneAnimation();
#if ENABLE_INPUT_SYSTEM
            if ((Keyboard.current?.vKey.wasPressedThisFrame ?? false) ||
                (Gamepad.current?.rightShoulder.wasPressedThisFrame ?? false)) AdvanceSceneView();
#else
            if (Input.GetKeyDown(KeyCode.V) || Input.GetKeyDown(KeyCode.JoystickButton5)) AdvanceSceneView();
#endif
            RevealSelectedChoice();
            bool overflow = bodyText.rectTransform.rect.height > bodyViewport.rect.height + 4f;
            scrollHint.gameObject.SetActive(overflow && bodyScroll.verticalNormalizedPosition > 0.02f);
            if (CancelPressed() || MenuPressed())
            {
                backAction?.Invoke();
                return;
            }

            CycleKeyboardFocus();
            float scroll = ScrollInput();
            if (Mathf.Abs(scroll) > 0.1f)
                bodyScroll.verticalNormalizedPosition = Mathf.Clamp01(bodyScroll.verticalNormalizedPosition + scroll * Time.unscaledDeltaTime);

            if (inStory && readAlong == null && PointerClicked(out var pos)) OnTextClicked(pos);

            // Si la selección se pierde (clic en el vacío), el teclado o el mando recuperan el primer botón.
            if (EventSystem.current.currentSelectedGameObject == null && buttonColumn.childCount > 0 && NavigationPressed())
                SelectButton(0);
        }

        void OnTextClicked(Vector2 screenPos)
        {
            var state = session.Engine.State;
            if (state != StoryStateId.Reading && state != StoryStateId.Choice) return;
            int index = TMP_TextUtilities.FindIntersectingWord(bodyText, screenPos, null);
            if (index < 0) return;
            string word = bodyText.textInfo.wordInfo[index].GetWord();

            if (session.Signals.TryNotice(session.Engine.CurrentNode, word)) return;

            var entry = session.Glossary.Find(word);
            if (entry == null)
            {
                Toast($"“{word}” is not in this story's glossary.");
                return;
            }
            PauseMenu();
            LookUp(entry, ShowGlossary);
        }

#if ENABLE_INPUT_SYSTEM
        static bool CancelPressed() =>
            (Keyboard.current?.escapeKey.wasPressedThisFrame ?? false) ||
            (Gamepad.current?.buttonEast.wasPressedThisFrame ?? false);

        static bool NavigationPressed()
        {
            var kb = Keyboard.current;
            if (kb != null && (kb.upArrowKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame ||
                               kb.tabKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) return true;
            var pad = Gamepad.current;
            return pad != null && (pad.dpad.ReadValue().sqrMagnitude > 0.25f || pad.leftStick.ReadValue().sqrMagnitude > 0.25f ||
                                   pad.buttonSouth.wasPressedThisFrame);
        }

        static float ScrollInput()
        {
            float v = Gamepad.current?.rightStick.ReadValue().y ?? 0f;
            if (Keyboard.current != null)
            {
                if (Keyboard.current.pageUpKey.isPressed) v += 1f;
                if (Keyboard.current.pageDownKey.isPressed) v -= 1f;
            }
            return v;
        }

        static bool PointerClicked(out Vector2 pos)
        {
            pos = Mouse.current?.position.ReadValue() ?? Vector2.zero;
            return Mouse.current?.leftButton.wasPressedThisFrame ?? false;
        }
#else
        static bool CancelPressed() => Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton1);
        static bool NavigationPressed() => Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.5f;
        static float ScrollInput() => (Input.GetKey(KeyCode.PageUp) ? 1f : 0f) - (Input.GetKey(KeyCode.PageDown) ? 1f : 0f);

        static bool PointerClicked(out Vector2 pos)
        {
            pos = Input.mousePosition;
            return Input.GetMouseButtonDown(0);
        }
#endif
    }
}
