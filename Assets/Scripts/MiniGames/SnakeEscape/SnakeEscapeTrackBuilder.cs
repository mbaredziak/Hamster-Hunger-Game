using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    [ExecuteInEditMode]
    public class SnakeEscapeTrackBuilder : MonoBehaviour
    {
        [SerializeField] private int _waypointCount = 12;
        [SerializeField] private Vector2 _ovalSize = new Vector2(20f, 12f);
        [SerializeField] private float _heightVariation = 1.5f;
        [SerializeField] private bool _regenerate = false;

        private void Update()
        {
            if (!_regenerate) return;
            _regenerate = false;
            Regenerate();
        }

        public void Regenerate()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                DestroyImmediate(transform.GetChild(i).gameObject);

            for (int i = 0; i < _waypointCount; i++)
            {
                float angle = i * Mathf.PI * 2f / _waypointCount;
                var child = new GameObject($"Waypoint_{i:00}");
                child.transform.SetParent(transform);
                child.transform.localPosition = new Vector3(
                    Mathf.Cos(angle) * _ovalSize.x,
                    Mathf.Sin(angle * 2f) * _heightVariation,
                    Mathf.Sin(angle) * _ovalSize.y);
            }
        }
    }
}