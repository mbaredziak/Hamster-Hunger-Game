using System.Collections.Generic;
using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    public class SplineTrack : MonoBehaviour
    {
        [SerializeField] private bool _closedLoop = true;
        [SerializeField] private int _samplesPerSegment = 20;
        [SerializeField] private float _autoOvalRadiusX = 22f;
        [SerializeField] private float _autoOvalRadiusZ = 14f;
        [SerializeField] private int _autoWaypointCount = 16;

        private Vector3[] _points;
        private float[] _distances;
        private float _totalLength;

        public float TotalLength => _totalLength;

        private void Awake() => BuildCache();

        [ContextMenu("Rebuild Track")]
        public void BuildCache()
        {
            var waypoints = new List<Vector3>();
            foreach (Transform child in transform)
                waypoints.Add(child.localPosition);

            if (waypoints.Count < 2)
            {
                AutoGenerateOval();
                waypoints.Clear();
                foreach (Transform child in transform)
                    waypoints.Add(child.localPosition);
            }

            int n = waypoints.Count;
            int segments = _closedLoop ? n : n - 1;
            int sampleCount = segments * _samplesPerSegment + 1;
            _points = new Vector3[sampleCount];
            _distances = new float[sampleCount];

            int idx = 0;
            for (int seg = 0; seg < segments; seg++)
            {
                Vector3 p0 = waypoints[_closedLoop ? (seg - 1 + n) % n : Mathf.Max(seg - 1, 0)];
                Vector3 p1 = waypoints[seg];
                Vector3 p2 = waypoints[(seg + 1) % n];
                Vector3 p3 = waypoints[(seg + 2) % n];

                int steps = (_closedLoop && seg == segments - 1) ? _samplesPerSegment - 1 : _samplesPerSegment;
                for (int i = 0; i < steps; i++)
                {
                    float u = (float)i / _samplesPerSegment;
                    _points[idx] = CatmullRom(p0, p1, p2, p3, u);
                    if (idx > 0) _distances[idx] = _distances[idx - 1] + Vector3.Distance(_points[idx - 1], _points[idx]);
                    idx++;
                }
            }

            if (_closedLoop && idx < sampleCount)
            {
                _points[idx] = _points[0];
                _distances[idx] = _distances[idx - 1] + Vector3.Distance(_points[idx - 1], _points[idx]);
                idx++;
            }

            _totalLength = _distances[idx - 1];
            for (int i = 0; i < idx; i++) _points[i] += transform.position;
        }

        private void AutoGenerateOval()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                DestroyImmediate(transform.GetChild(i).gameObject);

            for (int i = 0; i < _autoWaypointCount; i++)
            {
                float angle = i * Mathf.PI * 2f / _autoWaypointCount;
                var child = new GameObject($"Waypoint_{i:00}");
                child.transform.SetParent(transform);
                child.transform.localPosition = new Vector3(
                    Mathf.Cos(angle) * _autoOvalRadiusX,
                    0f,
                    Mathf.Sin(angle) * _autoOvalRadiusZ);
            }
        }

        private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t, t3 = t2 * t;
            return 0.5f * (2f * p1 + (-p0 + p2) * t
                + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2
                + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        public Vector3 GetPositionAtDistance(float distance)
        {
            if (_points == null || _points.Length < 2) return transform.position;
            distance = _closedLoop ? Mathf.Repeat(distance, _totalLength) : Mathf.Clamp(distance, 0f, _totalLength);

            int lo = 0, hi = _distances.Length - 1;
            while (lo < hi - 1)
            {
                int mid = (lo + hi) / 2;
                if (_distances[mid] <= distance) lo = mid; else hi = mid;
            }
            float segLen = _distances[hi] - _distances[lo];
            float frac = segLen > 0.0001f ? (distance - _distances[lo]) / segLen : 0f;
            return Vector3.Lerp(_points[lo], _points[hi], frac);
        }

        public Vector3 GetTangentAtDistance(float distance)
        {
            const float eps = 0.3f;
            var a = GetPositionAtDistance(distance - eps);
            var b = GetPositionAtDistance(distance + eps);
            var t = (b - a);
            return t.sqrMagnitude > 0.0001f ? t.normalized : transform.forward;
        }

        public Vector3 GetPositionWithLane(float distance, float laneOffset)
        {
            var pos = GetPositionAtDistance(distance);
            var tan = GetTangentAtDistance(distance);
            var right = Vector3.Cross(Vector3.up, tan).normalized;
            return pos + right * laneOffset;
        }
    }
}