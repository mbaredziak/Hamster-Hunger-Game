using System.Collections;
using Game.Composition;
using Game.Infrastructure;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeRoundController : MonoBehaviour
    {
        [SerializeField] private ScriptableInputScheme _input;
        [SerializeField] private SnakeEscapeBoard _board;
        [SerializeField] private float _eatAnimationDelay = 1.0f;
        [SerializeField] private AudioClip _fallbackMusic;

        private static readonly Color P1Color = new Color(0.95f, 0.2f, 0.2f, 1f);
        private static readonly Color P2Color = new Color(0.2f, 0.55f, 1f, 1f);

        private static int _p1Wins;
        private static int _p2Wins;

        private bool _reported;
        private bool _showEndMenu;
        private int _winnerIndex = -1;
        private string _countdownText = "";
        private Color _countdownColor = Color.white;
        private AudioSource _fallbackAudio;

        private Texture2D _panelBg;
        private GUIStyle _p1Style;
        private GUIStyle _p2Style;
        private GUIStyle _countdownStyle;
        private GUIStyle _winnerStyle;
        private GUIStyle _hintStyle;

        private void Start()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySnakeEscapeMusic();
            }
            else if (_fallbackMusic != null)
            {
                _fallbackAudio = gameObject.AddComponent<AudioSource>();
                _fallbackAudio.clip = _fallbackMusic;
                _fallbackAudio.loop = true;
                _fallbackAudio.volume = 0.5f;
                _fallbackAudio.Play();
            }

            _board.Initialize(_input);
            _board.OnRoundEnded += OnRoundEnded;
            _board.StartRound();
            StartCoroutine(RunRoundWithCountdown());
        }

        private void Update()
        {
            if (!_showEndMenu) return;

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                ContinueGame();
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                ExitGame();
            }
        }

        private IEnumerator RunRoundWithCountdown()
        {
            yield return null;
            yield return new WaitForEndOfFrame();

            for (int i = 3; i >= 0; i--)
            {
                _countdownText = i.ToString();
                _countdownColor = i == 0 ? new Color(0.25f, 0.95f, 0.35f, 1f) : Color.white;
                yield return new WaitForSeconds(0.85f);
            }

            _countdownText = "";

            while (!_board.IsRoundOver)
            {
                _board.Tick(Time.deltaTime, 0f);
                yield return null;
            }
        }

        private void OnRoundEnded(int winnerIndex)
        {
            if (_reported) return;
            _reported = true;
            _winnerIndex = winnerIndex;

            if (winnerIndex == 0) _p1Wins++;
            else if (winnerIndex == 1) _p2Wins++;

            if (_fallbackAudio != null) _fallbackAudio.Stop();
            StartCoroutine(ReportAfterEat(winnerIndex));
        }

        private IEnumerator ReportAfterEat(int winnerIndex)
        {
            yield return new WaitForSeconds(_eatAnimationDelay);

            if (GameManager.Instance != null)
                GameManager.Instance.ReportRoundResult(winnerIndex);

            _showEndMenu = true;
        }

        private void ContinueGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void ExitGame()
        {
            _p1Wins = 0;
            _p2Wins = 0;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            UnityEngine.Application.Quit();
#endif
        }

        private void OnGUI()
        {
            if (_p1Style == null)
            {
                _panelBg = new Texture2D(1, 1);
                _panelBg.SetPixel(0, 0, new Color(0.08f, 0.05f, 0.03f, 0.88f));
                _panelBg.Apply();

                _p1Style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 32,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = P1Color }
                };
                _p2Style = new GUIStyle(_p1Style)
                {
                    alignment = TextAnchor.UpperRight,
                    normal = { textColor = P2Color }
                };
                _countdownStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 130,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                _winnerStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 54,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true
                };
                _hintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 30,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = Color.white }
                };
            }

            GUI.Label(new Rect(30, 24, 360, 48), $"P1 Wygrane: {_p1Wins}", _p1Style);
            GUI.Label(new Rect(Screen.width - 390, 24, 360, 48), $"P2 Wygrane: {_p2Wins}", _p2Style);

            if (!string.IsNullOrEmpty(_countdownText))
            {
                _countdownStyle.normal.textColor = _countdownColor;
                GUI.Label(new Rect(0, Screen.height * 0.35f, Screen.width, 180), _countdownText, _countdownStyle);
            }

            if (_showEndMenu)
            {
                float boxW = Mathf.Min(Screen.width * 0.82f, 820f);
                float boxH = 340f;
                float boxX = (Screen.width - boxW) * 0.5f;
                float boxY = (Screen.height - boxH) * 0.5f;

                GUI.DrawTexture(new Rect(boxX, boxY, boxW, boxH), _panelBg);

                string winnerMsg = _winnerIndex == 0 ? "GRACZ 1 WYGRYWA!" :
                                   _winnerIndex == 1 ? "GRACZ 2 WYGRYWA!" : "REMIS!";
                _winnerStyle.normal.textColor = _winnerIndex == 0 ? P1Color :
                                                _winnerIndex == 1 ? P2Color : Color.white;

                GUI.Label(new Rect(boxX + 20, boxY + 35, boxW - 40, 80), winnerMsg, _winnerStyle);

                _hintStyle.normal.textColor = new Color(0.45f, 0.95f, 0.45f, 1f);
                GUI.Label(new Rect(boxX + 20, boxY + 150, boxW - 40, 50), "[ W ] lub [ ↑ ]  —  Zagraj ponownie", _hintStyle);

                _hintStyle.normal.textColor = new Color(1f, 0.48f, 0.42f, 1f);
                GUI.Label(new Rect(boxX + 20, boxY + 215, boxW - 40, 50), "[ S ] lub [ ↓ ]  —  Zakończ grę SnakeEscape", _hintStyle);
            }
        }
    }
}