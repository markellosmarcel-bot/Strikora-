using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Strikora.Input;
using Strikora.Teams;
using Strikora.Localization;

namespace Strikora.Gameplay
{
    /// <summary>
    /// Builds a touch-ready match HUD at runtime so generated arena scenes have real controls.
    /// Bind the controlled athlete after the team lineup has spawned.
    /// </summary>
    public sealed class RuntimeMatchHUD : MonoBehaviour
    {
        [Header("Match systems")]
        [SerializeField] private MatchScoreboard scoreboard;
        [SerializeField] private MatchClock clock;
        [SerializeField] private MatchFlowController footballFlow;
        [SerializeField] private BasketballMatchFlowController basketballFlow;
        [SerializeField] private bool basketballMode;
        [SerializeField] private TeamLineup homeLineup;

        private Text scoreText;
        private Text clockText;
        private Text phaseText;
        private Text selectionText;
        private GameObject preMatchGroup;
        private VirtualJoystick joystick;
        private AthleteController controlledAthlete;
        private AthleteBallActions ballActions;
        private FollowCamera followCamera;
        private bool sprinting;
        private Font uiFont;
        private StrikoraLocalization localization;

        private void Awake()
        {
            followCamera = FindObjectOfType<FollowCamera>();
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            EnsureEventSystem();
        }

        private void Start()
        {
            localization = FindObjectOfType<StrikoraLocalization>();
            BuildInterface();
            if (scoreboard != null) scoreboard.OnScoreChanged += RefreshScore;
            if (clock != null) clock.OnTimeChanged += RefreshClock;
            if (footballFlow != null) footballFlow.OnPhaseChanged += RefreshFootballPhase;
            if (basketballFlow != null) basketballFlow.OnPhaseChanged += RefreshBasketballPhase;
            RefreshScore(scoreboard != null ? scoreboard.HomeScore : 0,
                         scoreboard != null ? scoreboard.AwayScore : 0);
            RefreshClock(clock != null ? clock.Remaining : 0f);
            RefreshPhase();
        }

        private void OnDestroy()
        {
            if (scoreboard != null) scoreboard.OnScoreChanged -= RefreshScore;
            if (clock != null) clock.OnTimeChanged -= RefreshClock;
            if (footballFlow != null) footballFlow.OnPhaseChanged -= RefreshFootballPhase;
            if (basketballFlow != null) basketballFlow.OnPhaseChanged -= RefreshBasketballPhase;
        }

        private void Update()
        {
            if (controlledAthlete == null && homeLineup != null)
            {
                GameObject firstPlayer = homeLineup.GetFirstActivePlayer();
                if (firstPlayer != null) BindControlledAthlete(firstPlayer.GetComponent<AthleteController>());
            }
            if (controlledAthlete != null && joystick != null)
                controlledAthlete.Move(joystick.Value, sprinting);
        }

        public void SetHomeLineup(TeamLineup lineup) { homeLineup = lineup; }

        public void BindControlledAthlete(AthleteController controller)
        {
            if (ballActions != null) ballActions.SetKeyboardInputEnabled(false);
            controlledAthlete = controller;
            ballActions = controller != null ? controller.GetComponent<AthleteBallActions>() : null;
            if (ballActions != null) ballActions.SetKeyboardInputEnabled(true);
            if (followCamera != null) followCamera.SetTarget(controller != null ? controller.transform : null);
            if (controller != null)
            {
                SimpleTeamAI ai = controller.GetComponent<SimpleTeamAI>();
                if (ai != null) ai.enabled = false;
            }
        }

        private void BuildInterface()
        {
            GameObject canvasObject = new GameObject("STRIKORA Touch HUD", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            scoreText = CreateText(canvasObject.transform, "Score", "HOME  0 - 0  AWAY",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -42f),
                new Vector2(620f, 70f), 34, TextAnchor.MiddleCenter);
            clockText = CreateText(canvasObject.transform, "Clock", "00:00",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -100f),
                new Vector2(240f, 56f), 28, TextAnchor.MiddleCenter);
            phaseText = CreateText(canvasObject.transform, "Phase", "PRE-MATCH",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -150f),
                new Vector2(500f, 48f), 22, TextAnchor.MiddleCenter);

            preMatchGroup = new GameObject("Pre-Match Selection", typeof(RectTransform));
            preMatchGroup.transform.SetParent(canvasObject.transform, false);
            RectTransform preMatchRect = preMatchGroup.GetComponent<RectTransform>();
            preMatchRect.anchorMin = preMatchRect.anchorMax = new Vector2(0.5f, 0.5f);
            preMatchRect.anchoredPosition = Vector2.zero;
            preMatchRect.sizeDelta = new Vector2(620f, 260f);
            selectionText = CreateText(preMatchGroup.transform, "Duration", Localize("match.length", "MATCH LENGTH"),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 100f),
                new Vector2(500f, 50f), 24, TextAnchor.MiddleCenter);
            CreateButton(preMatchGroup.transform, "10 MIN", new Vector2(-170f, 42f), new Vector2(140f, 64f), () => SelectDuration(10));
            CreateButton(preMatchGroup.transform, "15 MIN", new Vector2(0f, 42f), new Vector2(140f, 64f), () => SelectDuration(15));
            CreateButton(preMatchGroup.transform, "30 MIN", new Vector2(170f, 42f), new Vector2(140f, 64f), () => SelectDuration(30));
            CreateButton(preMatchGroup.transform, "START", new Vector2(0f, -42f), new Vector2(220f, 72f), StartMatch);
            selectionText.text = Localize("match.length", "MATCH LENGTH") + ": " + MatchDurationSettings.SelectedMinutes + " MIN";

            CreateButton(canvasObject.transform, "PAUSE", new Vector2(830f, -80f), new Vector2(150f, 62f), PauseMatch,
                new Vector2(1f, 1f), new Vector2(1f, 1f));
            CreateButton(canvasObject.transform, "RESUME", new Vector2(830f, -155f), new Vector2(150f, 62f), ResumeMatch,
                new Vector2(1f, 1f), new Vector2(1f, 1f));
            CreateButton(canvasObject.transform, "CONTINUE", new Vector2(0f, -220f), new Vector2(220f, 68f), ContinuePeriod,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f));

            CreateJoystick(canvasObject.transform);
            CreateButton(canvasObject.transform, "PASS", new Vector2(-300f, 130f), new Vector2(160f, 82f), Pass,
                new Vector2(1f, 0f), new Vector2(1f, 0f));
            CreateButton(canvasObject.transform, "SHOOT", new Vector2(-125f, 130f), new Vector2(160f, 82f), Shoot,
                new Vector2(1f, 0f), new Vector2(1f, 0f));
            CreateButton(canvasObject.transform, "SPRINT", new Vector2(100f, 130f), new Vector2(160f, 82f), ToggleSprint,
                new Vector2(1f, 0f), new Vector2(1f, 0f));
        }

        private void CreateJoystick(Transform parent)
        {
            GameObject baseObject = new GameObject("Movement Joystick", typeof(RectTransform), typeof(Image), typeof(VirtualJoystick));
            baseObject.transform.SetParent(parent, false);
            RectTransform rect = baseObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(200f, 200f);
            rect.sizeDelta = new Vector2(220f, 220f);
            Image baseImage = baseObject.GetComponent<Image>();
            baseImage.color = new Color(0.08f, 0.1f, 0.14f, 0.58f);

            GameObject handleObject = new GameObject("Joystick Handle", typeof(RectTransform), typeof(Image));
            handleObject.transform.SetParent(baseObject.transform, false);
            RectTransform handle = handleObject.GetComponent<RectTransform>();
            handle.sizeDelta = new Vector2(86f, 86f);
            Image handleImage = handleObject.GetComponent<Image>();
            handleImage.color = new Color(0.85f, 0.9f, 1f, 0.82f);
            VirtualJoystick control = baseObject.GetComponent<VirtualJoystick>();
            control.ConfigureHandle(handle);
            joystick = control;
        }

        private void CreateButton(Transform parent, string caption, Vector2 position, Vector2 size,
            UnityEngine.Events.UnityAction action, Vector2? anchorMin = null, Vector2? anchorMax = null)
        {
            GameObject buttonObject = new GameObject(caption + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin ?? new Vector2(0.5f, 0.5f);
            rect.anchorMax = anchorMax ?? new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.08f, 0.22f, 0.38f, 0.9f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            Text label = CreateText(buttonObject.transform, "Label", LocalizeButton(caption), Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero, 22, TextAnchor.MiddleCenter);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            label.color = Color.white;
        }

        private Text CreateText(Transform parent, string objectName, string value,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.font = uiFont;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.text = value;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;
            GameObject eventObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(eventObject);
        }

        private void SelectDuration(int minutes)
        {
            bool changed = basketballMode
                ? basketballFlow != null && basketballFlow.SetMatchDurationMinutes(minutes)
                : footballFlow != null && footballFlow.SetMatchDurationMinutes(minutes);
            if (changed || (footballFlow == null && basketballFlow == null))
            {
                MatchDurationSettings.Select(minutes);
                if (selectionText != null) selectionText.text = Localize("match.length", "MATCH LENGTH") + ": " + minutes + " MIN";
            }
        }

        private void StartMatch()
        {
            if (basketballMode && basketballFlow != null) basketballFlow.StartMatch();
            else if (!basketballMode && footballFlow != null) footballFlow.StartMatch();
            if (preMatchGroup != null) preMatchGroup.SetActive(false);
        }

        private void PauseMatch()
        {
            if (basketballMode && basketballFlow != null) basketballFlow.PauseMatch();
            else if (!basketballMode && footballFlow != null) footballFlow.PauseMatch();
        }

        private void ResumeMatch()
        {
            if (basketballMode && basketballFlow != null) basketballFlow.ResumeMatch();
            else if (!basketballMode && footballFlow != null) footballFlow.ResumeMatch();
        }

        private void ContinuePeriod()
        {
            if (basketballMode && basketballFlow != null) basketballFlow.ContinueAfterBreak();
            else if (!basketballMode && footballFlow != null) footballFlow.ContinueAfterHalfTime();
        }

        private void Pass() { if (ballActions != null) ballActions.Pass(); }
        private void Shoot() { if (ballActions != null) ballActions.Shoot(); }
        private void ToggleSprint() { sprinting = !sprinting; }


        private string Localize(string key, string fallback)
        {
            return localization != null ? localization.Get(key) : fallback;
        }

        private string LocalizeButton(string caption)
        {
            switch (caption)
            {
                case "10 MIN": return Localize("match.minutes10", caption);
                case "15 MIN": return Localize("match.minutes15", caption);
                case "30 MIN": return Localize("match.minutes30", caption);
                case "START": return Localize("match.start", caption);
                case "PAUSE": return Localize("match.pause", caption);
                case "RESUME": return Localize("match.resume", caption);
                case "CONTINUE": return Localize("match.continue", caption);
                case "PASS": return Localize("match.pass", caption);
                case "SHOOT": return Localize("match.shoot", caption);
                case "SPRINT": return Localize("match.sprint", caption);
                default: return caption;
            }
        }

        private void RefreshScore(int home, int away)
        {
            if (scoreText != null) scoreText.text = Localize("match.home", "HOME") + "  " + home + "  -  " + away + "  " + Localize("match.away", "AWAY");
        }

        private void RefreshClock(float seconds)
        {
            if (clockText == null) return;
            int total = Mathf.CeilToInt(Mathf.Max(0f, seconds));
            clockText.text = (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }

        private void RefreshFootballPhase(MatchPhase phase)
        {
            if (phaseText == null) return;
            string key;
            switch (phase)
            {
                case MatchPhase.PreMatch: key = "match.prematch"; break;
                case MatchPhase.FirstPeriod: key = "match.firstperiod"; break;
                case MatchPhase.HalfTime: key = "match.halftime"; break;
                case MatchPhase.SecondPeriod: key = "match.secondperiod"; break;
                case MatchPhase.ExtraTime: key = "match.overtime"; break;
                case MatchPhase.Paused: key = "match.pause"; break;
                case MatchPhase.Finished: key = "match.finished"; break;
                default: key = "match.prematch"; break;
            }
            phaseText.text = Localize(key, phase.ToString());
        }

        private void RefreshBasketballPhase(BasketballPeriodPhase phase)
        {
            if (phaseText == null) return;
            if (phase == BasketballPeriodPhase.Playing)
                phaseText.text = Localize("match.quarter", "QUARTER") + " " +
                    basketballFlow.CurrentPeriod + " / " + basketballFlow.TotalPeriods;
            else
            {
                string key;
                switch (phase)
                {
                    case BasketballPeriodPhase.PreMatch: key = "match.prematch"; break;
                    case BasketballPeriodPhase.Break: key = "match.break"; break;
                    case BasketballPeriodPhase.Overtime: key = "match.overtime"; break;
                    case BasketballPeriodPhase.Paused: key = "match.pause"; break;
                    case BasketballPeriodPhase.Finished: key = "match.finished"; break;
                    default: key = "match.prematch"; break;
                }
                phaseText.text = Localize(key, phase.ToString());
            }
        }

        private void RefreshPhase()
        {
            if (basketballMode && basketballFlow != null) RefreshBasketballPhase(basketballFlow.Phase);
            else if (footballFlow != null) RefreshFootballPhase(footballFlow.Phase);
        }
    }
}
