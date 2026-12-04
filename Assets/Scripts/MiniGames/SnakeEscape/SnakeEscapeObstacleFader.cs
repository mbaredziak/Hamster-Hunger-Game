using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeObstacleFader : MonoBehaviour
    {
        [SerializeField] private float _opaqueDistance = 8f;
        [SerializeField] private float _transparentDistance = 30f;
        [Range(0f, 1f)] [SerializeField] private float _nearAlpha = 1f;
        [Range(0f, 1f)] [SerializeField] private float _farAlpha = 0.15f;
        [SerializeField] private float _lerpSpeed = 6f;

        private SnakeEscapeObstacle _obstacle;
        private SnakeEscapeBoard _board;
        private SplineTrack _track;
        private Material[] _materials;
        private float _currentAlpha = 1f;

        private void Start()
        {
            _obstacle = GetComponent<SnakeEscapeObstacle>();
            _board = FindAnyObjectByType<SnakeEscapeBoard>();
            _track = FindAnyObjectByType<SplineTrack>();

            var renderers = GetComponentsInChildren<Renderer>();
            _materials = new Material[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                _materials[i] = renderers[i].material;
                ConfigureTransparent(_materials[i]);
            }
        }

        private void Update()
        {
            if (_board == null || _track == null || _obstacle == null) return;

            int playerIndex = _obstacle.Lane <= 1 ? 0 : 1;
            float playerDist = _board.GetPlayerDistance(playerIndex);
            if (playerDist == float.MaxValue) return;

            float rawGap = _obstacle.DistanceAlongTrack - playerDist;
            if (rawGap < 0) rawGap += _track.TotalLength;

            float t = Mathf.InverseLerp(_opaqueDistance, _transparentDistance, rawGap);
            float targetAlpha = Mathf.Lerp(_nearAlpha, _farAlpha, t);
            _currentAlpha = Mathf.Lerp(_currentAlpha, targetAlpha, _lerpSpeed * Time.deltaTime);

            foreach (var mat in _materials)
            {
                var c = mat.color;
                c.a = _currentAlpha;
                mat.color = c;
            }
        }

        private void ConfigureTransparent(Material mat)
        {
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
    }
}