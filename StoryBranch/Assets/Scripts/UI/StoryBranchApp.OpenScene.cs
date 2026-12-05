using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StoryBranch
{
    public partial class StoryBranchApp
    {
        RectTransform glassFrame;
        RectTransform glassTrim;
        GameObject menuShade;
        Button sceneMenu;
        Button confirmAnswer;
        Button readAloudButton;
        int markedAnswer = -1;
        string pauseScene;
        float pausedBodyScroll;
        float pausedChoiceScroll;
        int pausedButton;
        string trackedEpisode;
        readonly Dictionary<string, float> visibleValues = new();
        readonly List<string> recentChanges = new();

        void BuildGlassFrame(RectTransform root)
        {
            var shade = Panel(root, "Menu shade", new Color(.045f, .09f, .08f, .62f));
            Stretch(shade, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            shade.GetComponent<Image>().raycastTarget = false;
            menuShade = shade.gameObject;
            glassFrame = Panel(root, "Reading glass", PanelColor);
            glassFrame.GetComponent<Image>().raycastTarget = false;
            glassTrim = Panel(glassFrame, "Terracotta rule", new Color(.92f, .62f, .47f, .90f));
            Stretch(glassTrim, Vector2.up, Vector2.one, Vector2.zero, new Vector2(0, 5));
            glassTrim.GetComponent<Image>().raycastTarget = false;
        }

        void BuildSceneActions(RectTransform root)
        {
            BuildViewControl(root);
            sceneMenu = CreateButton(root, "", PauseMenu, 72);
            sceneMenu.gameObject.name = "Story menu";
            var menuRect = (RectTransform)sceneMenu.transform;
            Stretch(menuRect, Vector2.one, Vector2.one, new Vector2(-116, -108), new Vector2(-44, -36));
            for (int i = 0; i < 3; i++)
            {
                var bar = Panel(menuRect, "Menu line", new Color(.99f, .93f, .80f));
                bar.GetComponent<Image>().raycastTarget = false;
                float y = (i - 1) * 11;
                Stretch(bar, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(-14, y - 1.5f), new Vector2(14, y + 1.5f));
            }
            confirmAnswer = CreateButton(root, "Confirm answer", ConfirmMarkedAnswer, 360);
            StylePrimary(confirmAnswer);
            readAloudButton = CreateButton(root, "Read aloud", () =>
            {
                if (readAlong == null) StartReadAloud();
                else { StopReadAloud(); bodyText.text = StoryBody(); }
            }, 220);
            Stretch((RectTransform)readAloudButton.transform, Vector2.zero, Vector2.zero,
                new Vector2(73, 51), new Vector2(280, 111));
        }

        void LayoutScreen(bool cinematic, bool question, int actions)
        {
            bool canOpenMenu = cinematic && inStory;
            menuShade.SetActive(!cinematic);
            glassFrame.gameObject.SetActive(cinematic);
            headerText.gameObject.SetActive(!cinematic);
            sceneMenu.gameObject.SetActive(canOpenMenu);
            confirmAnswer.gameObject.SetActive(question);
            readAloudButton.gameObject.SetActive(cinematic && session.Engine.State == StoryStateId.Reading && session.Data.options.readAloud);
            var bodyImage = storyBodyPanel.GetComponent<Image>();
            bodyImage.color = cinematic ? Color.clear : PanelColor;

            if (!cinematic)
            {
                Stretch(headerText.rectTransform, new Vector2(.095f, 1), new Vector2(.91f, 1), new Vector2(0, -144), new Vector2(0, -45));
                Stretch(storyBodyPanel, new Vector2(.095f, .13f), new Vector2(.57f, .80f), Vector2.zero, new Vector2(-18, 0));
                Stretch(choicesViewport, new Vector2(.585f, .13f), new Vector2(.905f, .80f), Vector2.zero, Vector2.zero);
                Stretch(bodyViewport, Vector2.zero, Vector2.one, new Vector2(34, 42), new Vector2(-34, -34));
                return;
            }

            var state = session.Engine.State;
            float top = question ? .53f : state == StoryStateId.Reading ? .46f : .53f;
            bool compactActions = state == StoryStateId.Reading || state == StoryStateId.Feedback;
            float choiceTop = question ? .365f : compactActions ? 0 : Mathf.Min(.33f, (.065f * actions) + .035f);
            const float right = .58f;
            Stretch(glassFrame, Vector2.zero, new Vector2(right, top), new Vector2(44, 34), Vector2.zero);
            Stretch(storyBodyPanel, new Vector2(0, choiceTop), new Vector2(right, top), new Vector2(44, compactActions ? 66 + 67 * actions : 6), Vector2.zero);
            Stretch(bodyViewport, Vector2.zero, Vector2.one, new Vector2(30, 33), new Vector2(-29, -23));

            if (compactActions)
                Stretch(choicesViewport, new Vector2(right, 0), new Vector2(right, 0), new Vector2(-450, 51), new Vector2(-29, 51 + 67 * actions));
            else
                Stretch(choicesViewport, Vector2.zero, new Vector2(right, choiceTop), new Vector2(73, question ? 118 : 50), new Vector2(-29, 0));

            Stretch((RectTransform)confirmAnswer.transform, new Vector2(right, 0), new Vector2(right, 0), new Vector2(-450, 50), new Vector2(-29, 110));
        }

        void SetReadAloudLabel(string text)
        {
            if (readAloudButton != null) readAloudButton.GetComponentInChildren<TextMeshProUGUI>().text = text;
        }

        static void StylePrimary(Button button)
        {
            var colors = button.colors;
            colors.normalColor = new Color(.90f, .83f, .66f, .94f);
            colors.highlightedColor = new Color(.97f, .88f, .71f, .97f);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = new Color(.83f, .71f, .55f, .98f);
            button.colors = colors;
            var label = button.GetComponentInChildren<TextMeshProUGUI>();
            label.color = button.interactable ? new Color(.07f, .15f, .12f) : new Color(.92f, .93f, .86f);
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
        }

        string AnswerLabel(string option, int index) =>
            $"<color={Accent}><b>{(char)('A' + index)}</b></color>    {option}" +
            (markedAnswer == index ? $"  <size=80%><color={Accent}>[Selected]</color></size>" : "");

        void MarkAnswer(int index)
        {
            markedAnswer = index;
            RefreshAnswerButtons();
            ConnectNavigation();
        }

        void RefreshAnswerButtons()
        {
            var options = session.Engine.CurrentQuestion.options;
            for (int i = 0; i < options.Count; i++)
            {
                var choice = buttonColumn.GetChild(i);
                var text = choice.GetComponentInChildren<TextMeshProUGUI>();
                text.text = AnswerLabel(options[i], i);
                choice.GetComponent<Image>().color = i == markedAnswer ? new Color(1f, .94f, .79f) : Color.white;
                choice.GetComponent<LayoutElement>().minHeight = Mathf.Max(60, text.GetPreferredValues(text.text, buttonColumn.rect.width - 46, 0).y + 20);
            }
            confirmAnswer.interactable = markedAnswer >= 0;
            StylePrimary(confirmAnswer);
            confirmAnswer.GetComponentInChildren<TextMeshProUGUI>().text = markedAnswer < 0
                ? "Choose an answer" : $"Confirm answer  {(char)('A' + markedAnswer)}  ›";
        }

        void ConfirmMarkedAnswer()
        {
            if (markedAnswer >= 0 && session.Engine.State == StoryStateId.Question)
                session.Engine.Answer(markedAnswer);
        }

        readonly List<Button> focusOrder = new();

        void ConnectNavigation()
        {
            focusOrder.Clear();
            for (int i = 0; i < buttonColumn.childCount; i++)
                focusOrder.Add(buttonColumn.GetChild(i).GetComponent<Button>());
            if (confirmAnswer.isActiveAndEnabled && confirmAnswer.interactable) focusOrder.Add(confirmAnswer);
            if (readAloudButton.isActiveAndEnabled) focusOrder.Add(readAloudButton);
            if (nextSceneView.isActiveAndEnabled) focusOrder.Add(nextSceneView);
            if (sceneMenu.isActiveAndEnabled) focusOrder.Add(sceneMenu);

            for (int i = 0; i < focusOrder.Count; i++)
            {
                var before = focusOrder[(i + focusOrder.Count - 1) % focusOrder.Count];
                var after = focusOrder[(i + 1) % focusOrder.Count];
                focusOrder[i].navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = before,
                    selectOnDown = after,
                    selectOnLeft = before,
                    selectOnRight = after
                };
            }
        }

        void CycleKeyboardFocus()
        {
#if ENABLE_INPUT_SYSTEM
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.tabKey.wasPressedThisFrame) return;
            bool backward = keyboard.shiftKey.isPressed;
#else
            if (!Input.GetKeyDown(KeyCode.Tab)) return;
            bool backward = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#endif
            if (focusOrder.Count == 0) return;
            var current = EventSystem.current.currentSelectedGameObject;
            int i = focusOrder.FindIndex(button => button.gameObject == current);
            int next = i < 0 ? (backward ? focusOrder.Count - 1 : 0)
                : (i + (backward ? focusOrder.Count - 1 : 1)) % focusOrder.Count;
            EventSystem.current.SetSelectedGameObject(focusOrder[next].gameObject);
        }

        static bool MenuPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Gamepad.current?.startButton.wasPressedThisFrame ?? false;
#else
            return Input.GetKeyDown(KeyCode.JoystickButton7);
#endif
        }

        void ResetInterfaceRun()
        {
            pauseScene = null;
            markedAnswer = -1;
            lastChoiceNode = null;
            trackedEpisode = null;
            recentChanges.Clear();
            visibleValues.Clear();
            displayedNode = null;
        }

        void UpdateEpisodeStatus()
        {
            var e = session.Engine;
            if (e.Episode == null) return;
            if (trackedEpisode != e.Episode.id)
            {
                visibleValues.Clear();
                recentChanges.Clear();
                trackedEpisode = e.Episode.id;
            }
            foreach (var def in e.Vars.Definitions)
            {
                if (!def.visible) continue;
                var now = e.Vars.Get(def.name);
                if (visibleValues.TryGetValue(def.name, out float previous) && !Mathf.Approximately(previous, now))
                {
                    string diff = (now > previous ? "+" : "−") + FormatMetric(Mathf.Abs(now - previous), def.decimals);
                    recentChanges.Add($"<color={Muted}>{e.CurrentNode?.heading}</color>\n{def.label}: {FormatMetric(previous, def.decimals)} → {FormatMetric(now, def.decimals)} ({diff})");
                    if (recentChanges.Count > 6) recentChanges.RemoveAt(0);
                }
                visibleValues[def.name] = now;
            }
        }

        static string FormatMetric(float value, int decimals) =>
            value.ToString("F" + decimals, System.Globalization.CultureInfo.InvariantCulture);

        void ShowEpisodeStatus()
        {
            var e = session.Engine;
            var content = new StringBuilder();
            foreach (var def in e.Vars.Definitions)
            {
                if (!def.visible) continue;
                content.AppendLine($"<b>{def.label ?? def.name}</b>  <color={Accent}>{FormatMetric(e.Vars.Get(def.name), def.decimals)}</color>");
                content.AppendLine($"<size=84%><color={Muted}>{MetricHint(def.name)}</color></size>\n");
            }
            content.AppendLine($"<b>Text {e.CurrentLevel}</b>  ·  {session.Glossary.Points} reading points");
            content.AppendLine($"<size=84%><color={Muted}>Reading points pay for glossary lookups. Text level adapts to reading comprehension.</color></size>");
            if (recentChanges.Count > 0)
                content.AppendLine("\n<b>Recent changes</b>\n" + string.Join("\n\n", recentChanges.AsEnumerable().Reverse()));
            Render("Episode status", content.ToString(), new() { ("Back to menu", PauseMenu) }, PauseMenu);
        }

        static string MetricHint(string name) => name switch
        {
            "nostalgia" => "How strongly Yesterday draws you back to the past.",
            "recuerdos_perdidos" => "Memories lost while using Yesterday.",
            "confianza_elena" => "How much Elena trusts you.",
            "soledad" => "How isolated you feel.",
            "vinculo_sol" => "How close you have become to Sol.",
            "vinculo_real" => "How connected you are to people in your life.",
            "aval_score" => "Your rating in Aval. It can affect access to opportunities.",
            "marta_score" => "Marta’s rating in Aval. It can change independently of yours.",
            _ => ""
        };
    }

    public sealed class StoryFocusRing : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        GameObject ring;

        public void Build()
        {
            var frame = new GameObject("Focus contour", typeof(RectTransform));
            var rect = frame.GetComponent<RectTransform>();
            rect.SetParent(transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            ring = frame;
            AddEdge(rect, Vector2.zero, Vector2.right, new Vector2(0, 0), new Vector2(0, 3));
            AddEdge(rect, Vector2.up, Vector2.one, new Vector2(0, -3), new Vector2(0, 0));
            AddEdge(rect, Vector2.zero, Vector2.up, new Vector2(0, 0), new Vector2(3, 0));
            AddEdge(rect, Vector2.right, Vector2.one, new Vector2(-3, 0), new Vector2(0, 0));
            ring.SetActive(false);
        }

        static void AddEdge(RectTransform parent, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            var edge = new GameObject("Focus edge", typeof(RectTransform), typeof(Image));
            var rect = edge.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            var image = edge.GetComponent<Image>();
            image.color = new Color(1f, .73f, .56f);
            image.raycastTarget = false;
        }

        public void OnSelect(BaseEventData _) => ring.SetActive(true);
        public void OnDeselect(BaseEventData _) => ring.SetActive(false);
    }
}
