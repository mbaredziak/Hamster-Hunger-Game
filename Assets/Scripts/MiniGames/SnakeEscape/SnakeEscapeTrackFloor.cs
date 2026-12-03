using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeTrackFloor : MonoBehaviour
    {
        [SerializeField] private SplineTrack _track;
        [SerializeField] private GameObject _segmentPrefab;
        [SerializeField] private float _segmentLength = 2f;
        [SerializeField] private float _trackWidth = 6f;

        private void Start()
        {
            if (_track == null || _segmentPrefab == null) return;
            int count = Mathf.CeilToInt(_track.TotalLength / _segmentLength);
            for (int i = 0; i < count; i++)
            {
                float d = i * _segmentLength;
                var pos = _track.GetPositionAtDistance(d);
                var tan = _track.GetTangentAtDistance(d);
                var seg = Instantiate(_segmentPrefab, pos, Quaternion.LookRotation(tan, Vector3.up), transform);
                seg.transform.localScale = new Vector3(_trackWidth, 0.1f, _segmentLength * 1.05f);
            }
        }
    }
}