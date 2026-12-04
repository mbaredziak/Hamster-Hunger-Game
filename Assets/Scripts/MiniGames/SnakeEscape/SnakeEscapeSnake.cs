using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeSnake : MonoBehaviour
    {
        [SerializeField] private SnakeEscapeBoard _board;
        [SerializeField] private SplineTrack _track;
        [SerializeField] private float _behindDistance = 3.0f;
        [SerializeField] private float _smoothSpeed = 5f;
        [SerializeField] private float _laneOffset = -2.5f;
        [SerializeField] private bool _mirror = true;
        [SerializeField] private float _verticalOffset = 0.15f;
        [SerializeField] private float _yawY = -125f;
        [SerializeField] private float _pitchX = 0f;
        [SerializeField] private float _rollZ = -15f;
        [SerializeField] private float _scaleMultiplier = 0.3f;
        [SerializeField] private SnakeCrawler _crawler;

        private float _currentDistance;
        private Renderer _renderer;

        private void Awake()
        {
            _renderer = GetComponentInChildren<Renderer>();
        }

        private void Start()
        {
            var s = Vector3.one * _scaleMultiplier;
            if (_mirror) s.x = -Mathf.Abs(s.x);
            transform.localScale = s;

            if (_board != null)
                _currentDistance = _board.GetInnerHamsterDistance() - _behindDistance;
        }

        private void Update()
        {
            if (_board == null || _track == null) return;

            if (_board.IsRoundOver)
            {
                if (_crawler != null) _crawler.SetGameSpeed(0.1f);
                return;
            }

            float targetDist = _board.GetInnerHamsterDistance() - _behindDistance;
            _currentDistance = Mathf.Lerp(_currentDistance, targetDist, _smoothSpeed * Time.deltaTime);

            var pos = _track.GetPositionWithLane(_currentDistance, _laneOffset);
            transform.position = pos;

            if (_renderer == null) _renderer = GetComponentInChildren<Renderer>();
            if (_renderer != null)
            {
                float currentBottom = _renderer.bounds.min.y;
                transform.position += Vector3.up * (_verticalOffset - currentBottom);
            }

            var tan = _track.GetTangentAtDistance(_currentDistance);
            if (tan.sqrMagnitude > 0.0001f)
            {
                var baseRot = Quaternion.LookRotation(tan, Vector3.up);
                transform.rotation = baseRot
                    * Quaternion.AngleAxis(_yawY, Vector3.up)
                    * Quaternion.AngleAxis(_pitchX, Vector3.right)
                    * Quaternion.AngleAxis(_rollZ, Vector3.forward);
            }

            if (_crawler != null) _crawler.SetGameSpeed(_board.CurrentSpeed * 10f);
        }

        private void OnDrawGizmosSelected()
        {
            if (_renderer == null) _renderer = GetComponentInChildren<Renderer>();
            if (_renderer == null) return;
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireCube(_renderer.bounds.center, _renderer.bounds.size);
        }
    }
}