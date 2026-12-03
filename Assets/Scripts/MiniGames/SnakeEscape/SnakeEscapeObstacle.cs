using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    public enum ObstacleType { LowWall, HighWall, FullBlock }

    public class SnakeEscapeObstacle : MonoBehaviour
    {
        [SerializeField] private ObstacleType _type = ObstacleType.LowWall;
        [SerializeField] private float _depth = 0.55f;
        [SerializeField] private float _obstacleWidth = 1.15f;
        [SerializeField] private float _lowWallHeight = 0.85f;
        [SerializeField] private float _crouchClearance = 1.15f;

        public ObstacleType Type => _type;
        public int Lane { get; private set; }
        public float DistanceAlongTrack { get; private set; }
        public float Depth => _depth;

        private Renderer _renderer;

        public float BottomWorld => WorldBounds.min.y;
        public float TopWorld => WorldBounds.max.y;

        private Bounds WorldBounds
        {
            get
            {
                if (_renderer == null) _renderer = GetComponentInChildren<Renderer>();
                return _renderer != null
                    ? _renderer.bounds
                    : new Bounds(transform.position, Vector3.one * 0.5f);
            }
        }

        private void Awake()
        {
            _renderer = GetComponentInChildren<Renderer>();
        }

        public void Configure(int lane, float distance, SplineTrack track, float ceilingHeight, float trackWidth)
        {
            Lane = lane;
            DistanceAlongTrack = distance;

            float laneOffset = (lane - 1.5f) * 1.5f;
            float halfTrack = trackWidth * 0.5f;
            float width = _obstacleWidth;

            if (lane == 0)
            {
                float rightEdge = laneOffset + width * 0.5f;
                width = rightEdge - (-halfTrack);
                laneOffset = -halfTrack + width * 0.5f;
            }
            else if (lane == 3)
            {
                float leftEdge = laneOffset - width * 0.5f;
                width = halfTrack - leftEdge;
                laneOffset = halfTrack - width * 0.5f;
            }

            float topReach = ceilingHeight + 0.35f;

            float targetHeight = _type switch
            {
                ObstacleType.LowWall => _lowWallHeight,
                ObstacleType.HighWall => Mathf.Max(0.5f, topReach - _crouchClearance),
                _ => topReach
            };

            transform.localScale = new Vector3(width, targetHeight, _depth);
            transform.position = track.GetPositionWithLane(distance, laneOffset);

            var tan = track.GetTangentAtDistance(distance);
            if (tan.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(tan, Vector3.up);

            if (_renderer == null) _renderer = GetComponentInChildren<Renderer>();
            if (_renderer != null)
            {
                float targetBottomY = _type == ObstacleType.HighWall ? _crouchClearance : 0f;
                float currentBottomY = _renderer.bounds.min.y;
                transform.position += Vector3.up * (targetBottomY - currentBottomY);
            }
        }
    }
}