using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeUI : MonoBehaviour
    {
        public static readonly Color Player1Color = new Color(0.95f, 0.2f, 0.2f, 1f);
        public static readonly Color Player2Color = new Color(0.2f, 0.55f, 1f, 1f);

        private Canvas _canvas;
        private Text _countdownText;
        private Text _p1WinsText;
        private Text _p2WinsText;
        private GameObject _endPanel;
        private Text _winnerText;
        private Button _continueButton;
        private Button _exitButton;

        private Action _onContinue;
        private Action _onExit;

        private void Awake()
        {
            BuildUI();
        }

        private void Update()
        {
            if (_endPanel != null && _endPanel.activeSelf)
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                {
                    _onContinue?.Invoke();
                }
                else if (Input.GetKeyDown(KeyCode.Escape))
                {
                    _onExit?.Invoke();
                }
            }
        }

        private void BuildUI()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            var canvasGo = new GameObject("SnakeEscapeCanvas");
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();

            _p1WinsText = CreateText(canvasGo.transform, "P1Wins", font, 42, Player1Color, TextAnchor.UpperLeft);
            SetRect(_p1WinsText.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -30), new Vector2(450, 70));

            _p2WinsText = CreateText(canvasGo.transform, "P2Wins", font, 42, Player2Color, TextAnchor.UpperRight);
            SetRect(_p2WinsText.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -30), new Vector2(450, 70));

            _countdownText = CreateText(canvasGo.transform, "Countdown", font, 140, Color.white, TextAnchor.MiddleCenter);
            SetRect(_countdownText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600, 260));
            _countdownText.gameObject.SetActive(false);

            _endPanel = new GameObject("EndPanel");
            _endPanel.transform.SetParent(canvasGo.transform, false);
            var panelImg = _endPanel.AddComponent<Image>();
            panelImg.color = new Color(0f, 0f, 0f, 0.72f);
            SetRect(panelImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760, 380));

            _winnerText = CreateText(_endPanel.transform, "WinnerText", font, 54, Color.white, TextAnchor.MiddleCenter);
            SetRect(_winnerText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -55), new Vector2(700, 90));

            var questionText = CreateText(_endPanel.transform, "QuestionText", font, 30, new Color(0.92f, 0.92f, 0.92f, 1f), TextAnchor.MiddleCenter);
            questionText.text = "Czy chcesz kontynuować?";
            SetRect(questionText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 15), new Vector2(650, 60));

            _continueButton = CreateButton(_endPanel.transform, "ContinueBtn", "Kontynuuj [Enter]", font, new Color(0.18f, 0.65f, 0.3f, 1f), new Vector2(-165, -95));
            _exitButton = CreateButton(_endPanel.transform, "ExitBtn", "Wyjdź [Esc]", font, new Color(0.75f, 0.22f, 0.22f, 1f), new Vector2(165, -95));

            _continueButton.onClick.AddListener(() => _onContinue?.Invoke());
            _exitButton.onClick.AddListener(() => _onExit?.Invoke());

            _endPanel.SetActive(false);
            UpdateWins(0, 0);
        }

        public void UpdateWins(int p1Wins, int p2Wins)
        {
            if (_p1WinsText != null) _p1WinsText.text = $"Gracz 1: {p1Wins}";
            if (_p2WinsText != null) _p2WinsText.text = $"Gracz 2: {p2Wins}";
        }

        public void ShowCountdown(string value, Color color)
        {
            if (_countdownText == null) return;
            _countdownText.gameObject.SetActive(true);
            _countdownText.text = value;
            _countdownText.color = color;
        }

        public void HideCountdown()
        {
            if (_countdownText != null) _countdownText.gameObject.SetActive(false);
        }

        public void ShowEndPanel(int winnerIndex, Action onContinue, Action onExit)
        {
            _onContinue = onContinue;
            _onExit = onExit;

            if (winnerIndex == 0)
            {
                _winnerText.text = "GRACZ 1 WYGRYWA!";
                _winnerText.color = Player1Color;
            }
            else if (winnerIndex == 1)
            {
                _winnerText.text = "GRACZ 2 WYGRYWA!";
                _winnerText.color = Player2Color;
            }
            else
            {
                _winnerText.text = "REMIS!";
                _winnerText.color = Color.white;
            }

            _endPanel.SetActive(true);
        }

        public void HideEndPanel()
        {
            if (_endPanel != null) _endPanel.SetActive(false);
        }

        private Text CreateText(Transform parent, string name, Font font, int fontSize, Color color, TextAnchor align)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.fontStyle = FontStyle.Bold;
            text.color = color;
            text.alignment = align;

            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(3, -3);
            return text;
        }

        private Button CreateButton(Transform parent, string name, string label, Font font, Color bgColor, Vector2 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            SetRect(img.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(280, 72));

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            var txt = CreateText(go.transform, "Label", font, 26, Color.white, TextAnchor.MiddleCenter);
            txt.text = label;
            SetRect(txt.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            return btn;
        }

        private void SetRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }
    }
}