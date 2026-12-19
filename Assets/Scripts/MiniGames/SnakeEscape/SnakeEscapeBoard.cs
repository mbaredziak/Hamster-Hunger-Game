using System;
using System.Collections.Generic;
using Game.Infrastructure;
using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeBoard : MonoBehaviour
    {
        [SerializeField] private SplineTrack _track;
        [SerializeField] private SnakeEscapePlayer _player1;
        [SerializeField] private SnakeEscapePlayer _player2;
        [SerializeField] private Transform _obstaclesRoot;
        [SerializeField] private Transform _snakeTransform;

        [SerializeField] private SnakeEscapeObstacle _lowWallPrefab;
        [SerializeField] private SnakeEscapeObstacle _highWallPrefab;
        [SerializeField] private SnakeEscapeObstacle _fullBlockPrefab;

        [Header("Rozstaw przeszkód i start")]
        [SerializeField] private int _obstacleCount = 2;
        [SerializeField] private float _minObstacleGap = 55f;
        [SerializeField] private float _playerStartDistance = 14f;
        [SerializeField] private float _safeZoneStart = 45f;
        [SerializeField] private float _safeZoneEnd = 35f;
        [SerializeField] private float _spacingJitter = 2f;

        [Header("Wąż")]
        [SerializeField] private float _snakeScaleMultiplier = 2.0f;

        [SerializeField] private float _ceilingHeight = 5.5f;
        [SerializeField] private float _trackWidth = 6.5f;
        [SerializeField] private int _archCount = 16;
        [SerializeField] private float _pillarAvoidRadius = 1.6f;

        [SerializeField] private float _baseSpeedMultiplier = 0.6f;
        [SerializeField] private float _maxSpeedMultiplier = 1.8f;
        [SerializeField] private float _rampUpDuration = 60f;

        public event Action<int> OnRoundEnded;
        public bool IsRoundOver { get; private set; }
        public float CurrentSpeed { get; private set; }

        private readonly List<SnakeEscapeObstacle> _obstacles = new List<SnakeEscapeObstacle>();
        private float _elapsed;

        public void Initialize(ScriptableInputScheme scheme)
        {
            _track.BuildCache();
            _player1.Initialize(0, scheme, _track, _playerStartDistance, 0);
            _player2.Initialize(1, scheme, _track, _playerStartDistance, 3);

            if (_snakeTransform != null)
            {
                _snakeTransform.localScale = Vector3.one * _snakeScaleMultiplier;
            }

            GenerateObstacles();
        }

        private void GenerateObstacles()
        {
            foreach (var ob in _obstacles) if (ob != null) Destroy(ob.gameObject);
            _obstacles.Clear();

            float total = _track.TotalLength;
            float startDist = Mathf.Clamp(_playerStartDistance + _safeZoneStart, 0f, total * 0.4f);
            float maxAllowedDist = Mathf.Clamp(total - _safeZoneEnd, total * 0.6f, total);
            float usable = maxAllowedDist - startDist;

            Debug.Log($"[SnakeEscape] TotalLength={total:F1}, start={startDist:F1}, end={maxAllowedDist:F1}, usable={usable:F1}");

            if (usable <= 1f || _obstacleCount <= 0) return;

            int count = Mathf.Max(1, _obstacleCount);
            if (_minObstacleGap > 0f)
            {
                int maxByGap = Mathf.Max(1, Mathf.FloorToInt(usable / _minObstacleGap));
                count = Mathf.Min(count, maxByGap);
            }

            float baseSpacing = usable / count;
            float archSpacing = _archCount > 0 ? total / _archCount : 0f;

            for (int i = 0; i < count; i++)
            {
                float jitter = UnityEngine.Random.Range(-_spacingJitter, _spacingJitter);
                float dist = Mathf.Clamp(startDist + (i + 0.5f) * baseSpacing + jitter, startDist, maxAllowedDist);

                if (archSpacing > 0f)
                {
                    float mod = dist % archSpacing;
                    if (mod < _pillarAvoidRadius)
                        dist += (_pillarAvoidRadius - mod);
                    else if (archSpacing - mod < _pillarAvoidRadius)
                        dist -= (_pillarAvoidRadius - (archSpacing - mod));
                }

                ObstacleType type = (ObstacleType)UnityEngine.Random.Range(0, 3);
                int p1Lane = UnityEngine.Random.Range(0, 2);
                int p2Lane = 3 - p1Lane;

                var prefab = type switch
                {
                    ObstacleType.LowWall => _lowWallPrefab,
                    ObstacleType.HighWall => _highWallPrefab,
                    _ => _fullBlockPrefab
                };

                SpawnObstacleAt(p1Lane, dist, prefab, type);
                SpawnObstacleAt(p2Lane, dist, prefab, type);
            }
        }

        private void SpawnObstacleAt(int lane, float dist, SnakeEscapeObstacle prefab, ObstacleType type)
        {
            if (prefab == null) return;
            var ob = Instantiate(prefab, _obstaclesRoot != null ? _obstaclesRoot : transform);
            ob.Configure(lane, dist, _track, _ceilingHeight, _trackWidth);
            DecorateObstacle(ob.gameObject, type);
            _obstacles.Add(ob);
        }

        private void DecorateObstacle(GameObject ob, ObstacleType type)
        {
            Color bodyColor = type switch
            {
                ObstacleType.LowWall => new Color(0.56f, 0.34f, 0.18f),
                ObstacleType.HighWall => new Color(0.36f, 0.25f, 0.18f),
                _ => new Color(0.45f, 0.31f, 0.22f)
            };

            var rends = ob.GetComponentsInChildren<Renderer>();
            foreach (var r in rends)
            {
                if (r.material != null)
                {
                    if (r.material.HasProperty("_BaseColor")) r.material.SetColor("_BaseColor", bodyColor);
                    if (r.material.HasProperty("_Color")) r.material.SetColor("_Color", bodyColor);
                }
            }
        }

        public void StartRound()
        {
            IsRoundOver = false;
            CurrentSpeed = _baseSpeedMultiplier;
            _elapsed = 0f;
        }

        public void Tick(float dt, float difficulty01)
        {
            if (IsRoundOver) return;

            _elapsed += dt;
            float t = Mathf.Clamp01(_elapsed / _rampUpDuration);
            CurrentSpeed = Mathf.Lerp(_baseSpeedMultiplier, _maxSpeedMultiplier, t);

            float oldP1 = _player1.DistanceAlongTrack;
            float oldP2 = _player2.DistanceAlongTrack;

            _player1.Tick(dt, CurrentSpeed);
            _player2.Tick(dt, CurrentSpeed);

            float newP1 = _player1.DistanceAlongTrack;
            float newP2 = _player2.DistanceAlongTrack;

            bool p1Dead = false, p2Dead = false;

            foreach (var ob in _obstacles)
            {
                if (ob == null) continue;
                if (!p1Dead && _player1.IntersectsOnPath(ob, oldP1, newP1)) { _player1.Kill(_snakeTransform); p1Dead = true; }
                if (!p2Dead && _player2.IntersectsOnPath(ob, oldP2, newP2)) { _player2.Kill(_snakeTransform); p2Dead = true; }
            }

            if (p1Dead && p2Dead) EndRound(UnityEngine.Random.Range(0, 2));
            else if (p1Dead) EndRound(1);
            else if (p2Dead) EndRound(0);
        }

        public float GetPlayerDistance(int playerIndex)
        {
            var p = playerIndex == 0 ? _player1 : _player2;
            return p != null && p.IsAlive ? p.DistanceAlongTrack : float.MaxValue;
        }

        public float GetCameraTargetDistance()
        {
            if (_player1.IsAlive && _player2.IsAlive)
                return (_player1.DistanceAlongTrack + _player2.DistanceAlongTrack) * 0.5f;
            if (_player1.IsAlive) return _player1.DistanceAlongTrack;
            if (_player2.IsAlive) return _player2.DistanceAlongTrack;
            return _player1.DistanceAlongTrack;
        }

        public float GetNearestAliveDistance()
        {
            if (_player1.IsAlive && _player2.IsAlive)
                return Mathf.Min(_player1.DistanceAlongTrack, _player2.DistanceAlongTrack);
            if (_player1.IsAlive) return _player1.DistanceAlongTrack;
            if (_player2.IsAlive) return _player2.DistanceAlongTrack;
            return _player1.DistanceAlongTrack;
        }

        public float GetInnerHamsterDistance()
        {
            if (_player1.IsAlive && _player2.IsAlive)
            {
                float p1Inner = Mathf.Abs(_player1.Lane - 1.5f);
                float p2Inner = Mathf.Abs(_player2.Lane - 1.5f);
                return p1Inner <= p2Inner ? _player1.DistanceAlongTrack : _player2.DistanceAlongTrack;
            }
            if (_player1.IsAlive) return _player1.DistanceAlongTrack;
            if (_player2.IsAlive) return _player2.DistanceAlongTrack;
            return _player1.DistanceAlongTrack;
        }

        private void EndRound(int winner)
        {
            if (IsRoundOver) return;
            IsRoundOver = true;
            OnRoundEnded?.Invoke(winner);
        }
    }
}