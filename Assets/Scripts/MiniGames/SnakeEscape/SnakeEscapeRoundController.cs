using System.Collections;
using Game.Composition;
using Game.Infrastructure;
using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeRoundController : MonoBehaviour
    {
        [SerializeField] private ScriptableInputScheme _input;
        [SerializeField] private SnakeEscapeBoard _board;
        [SerializeField] private float _eatAnimationDelay = 1.0f;
        [SerializeField] private AudioClip _fallbackMusic;

        private bool _reported;
        private AudioSource _fallbackAudio;
        private GUIStyle _labelStyle;
        private GUIStyle _centerStyle;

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
            StartCoroutine(RunRound());
        }

        private IEnumerator RunRound()
        {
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
            if (_fallbackAudio != null) _fallbackAudio.Stop();
            StartCoroutine(ReportAfterEat(winnerIndex));
        }

        private IEnumerator ReportAfterEat(int winnerIndex)
        {
            yield return new WaitForSeconds(_eatAnimationDelay);

            if (GameManager.Instance != null)
                GameManager.Instance.ReportRoundResult(winnerIndex);
        }

        private void OnGUI()
        {
            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 22,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = new Color(0.95f, 0.88f, 0.70f) }
                };
                _centerStyle = new GUIStyle(_labelStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 28 };
            }

            float dist1 = _board != null ? _board.GetPlayerDistance(0) : 0;
            float dist2 = _board != null ? _board.GetPlayerDistance(1) : 0;

            GUI.Label(new Rect(20, 20, 400, 30), $"P1: {dist1:F0} m", _labelStyle);
            GUI.Label(new Rect(Screen.width - 220, 20, 200, 30), $"P2: {dist2:F0} m", _labelStyle);

            if (_board != null && _board.IsRoundOver)
                GUI.Label(new Rect(0, Screen.height * 0.45f, Screen.width, 60),
                          "KONIEC RUNDY", new GUIStyle(_centerStyle) { fontSize = 48 });
        }
    }
}