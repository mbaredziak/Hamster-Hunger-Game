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

        [SerializeField] private int _obstacleCount = 12;
        [SerializeField] private float _safeZoneStart = 25f;
        [SerializeField] private float _spacingJitter = 2f;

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
            _player1.Initialize(0, scheme, _track, 0f, 0);
            _player2.Initialize(1, scheme, _track, 0f, 3);
            GenerateObstacles();
        }

        private void GenerateObstacles()
        {
            foreach (var ob in _obstacles) if (ob != null) Destroy(ob.gameObject);
            _obstacles.Clear();

            float usable = _track.TotalLength - _safeZoneStart;
            float baseSpacing = usable / _obstacleCount;
            float archSpacing = _archCount > 0 ? _track.TotalLength / _archCount : 0f;

            for (int i = 0; i < _obstacleCount; i++)
            {
                float jitter = UnityEngine.Random.Range(-_spacingJitter, _spacingJitter);
                float dist = _safeZoneStart + (i + 0.5f) * baseSpacing + jitter;

                if (archSpacing > 0f)
                {
                    float mod = dist % archSpacing;
                    if (mod < _pillarAvoidRadius)
                        dist += (_pillarAvoidRadius - mod);
                    else if (archSpacing - mod < _pillarAvoidRadius)
                        dist -= (_pillarAvoidRadius - (archSpacing - mod));
                }

                if (dist >= _track.TotalLength) break;

                ObstacleType type = (ObstacleType)UnityEngine.Random.Range(0, 3);
                int p1Lane = UnityEngine.Random.Range(0, 2);
                int p2Lane = 3 - p1Lane;

                var prefab = type switch
                {
                    ObstacleType.LowWall => _lowWallPrefab,
                    ObstacleType.HighWall => _highWallPrefab,
                    _ => _fullBlockPrefab
                };

                SpawnObstacleAt(p1Lane, dist, prefab);
                SpawnObstacleAt(p2Lane, dist, prefab);
            }
        }

        private void SpawnObstacleAt(int lane, float dist, SnakeEscapeObstacle prefab)
        {
            var ob = Instantiate(prefab, _obstaclesRoot != null ? _obstaclesRoot : transform);
            ob.Configure(lane, dist, _track, _ceilingHeight, _trackWidth);
            _obstacles.Add(ob);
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