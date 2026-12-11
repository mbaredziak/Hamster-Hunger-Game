using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeCamera : MonoBehaviour
    {
        [SerializeField] private SnakeEscapeBoard _board;
        [SerializeField] private SplineTrack _track;
        [SerializeField] private float _behindDistance = 6f;
        [SerializeField] private float _height = 3f;
        [SerializeField] private float _lookAheadDistance = 10f;
        [SerializeField] private float _lookAtHeight = 1f;
        [SerializeField] private float _smoothTime = 0.04f;
        [SerializeField] private float _baseFov = 60f;
        [SerializeField] private float _maxFov = 78f;

        private Vector3 _velocity;
        private Camera _cam;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (_board == null || _track == null) return;

            float dist = _board.GetCameraTargetDistance();
            var behindPos = _track.GetPositionAtDistance(dist - _behindDistance) + Vector3.up * _height;
            var lookAtPos = _track.GetPositionAtDistance(dist + _lookAheadDistance) + Vector3.up * _lookAtHeight;

            transform.position = Vector3.SmoothDamp(transform.position, behindPos, ref _velocity, _smoothTime);
            transform.LookAt(lookAtPos);

            if (_cam != null)
            {
                float speedT = Mathf.InverseLerp(0.6f, 1.8f, _board.CurrentSpeed);
                _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, Mathf.Lerp(_baseFov, _maxFov, speedT), Time.deltaTime * 4f);
            }
        }
    }
}