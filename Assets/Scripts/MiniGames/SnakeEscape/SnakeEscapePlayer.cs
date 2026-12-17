using System.Collections;
using Game.Infrastructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapePlayer : MonoBehaviour
    {
        [SerializeField] private float _baseForwardSpeed = 10f;
        [SerializeField] private float _laneWidth = 1.5f;
        [SerializeField] private float _laneLerpSpeed = 12f;
        [SerializeField] private int _minLane = 0;
        [SerializeField] private int _maxLane = 1;

        [SerializeField] private float _jumpHeight = 2.0f;
        [SerializeField] private float _jumpDuration = 0.55f;
        [SerializeField] private float _crouchDuration = 0.45f;
        [SerializeField] private float _crouchScaleY = 0.4f;
        [SerializeField] private float _hitboxDepth = 0.6f;
        [SerializeField] private float _ringHeightOffset = 0.45f;

        public bool IsAlive { get; private set; }
        public float DistanceAlongTrack { get; private set; }
        public int Lane { get; private set; }

        public float CurrentHitboxHeight
        {
            get
            {
                if (_renderer == null) _renderer = GetComponentInChildren<Renderer>();
                return _renderer != null ? _renderer.bounds.size.y : 1.2f;
            }
        }

        private PlayerInput _input;
        private SplineTrack _track;
        private Renderer _renderer;
        private Transform _groundRing;

        private float _jumpTimer;
        private float _crouchTimer;
        private bool _isJumping;
        private bool _isCrouching;
        private float _currentLateralOffset;
        private float _targetLateralOffset;

        private void Awake()
        {
            _renderer = GetComponentInChildren<Renderer>();
        }

        public void Initialize(int playerIndex, ScriptableInputScheme scheme,
                               SplineTrack track, float startDistance, int startLane)
        {
            _input = new PlayerInput(scheme, playerIndex);
            _track = track;
            DistanceAlongTrack = startDistance;
            Lane = startLane;
            _targetLateralOffset = LaneOffsetFor(Lane);
            _currentLateralOffset = _targetLateralOffset;
            IsAlive = true;

            CreateGroundRing(playerIndex == 0 ? new Color(1f, 0.15f, 0.15f, 1f) : new Color(0.15f, 0.5f, 1f, 1f));
            UpdateTransform();
        }

        private void CreateGroundRing(Color ringColor)
        {
            if (_groundRing != null) Destroy(_groundRing.gameObject);

            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "PlayerRing";
            Destroy(ring.GetComponent<Collider>());
            ring.transform.localPosition = new Vector3(0f, 0.025f, 0f);
            ring.transform.localScale = new Vector3(0.95f, 0.025f, 0.95f);

            var rend = ring.GetComponent<Renderer>();
            rend.shadowCastingMode = ShadowCastingMode.Off;
            rend.receiveShadows = false;

            Shader sh = Shader.Find("Universal Render Pipeline/Unlit")
                        ?? Shader.Find("Unlit/Color")
                        ?? (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.defaultShader : Shader.Find("Standard"));

            var mat = new Material(sh);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", ringColor);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", ringColor);
            mat.color = ringColor;

            rend.material = mat;
            _groundRing = ring.transform;
        }

        public void Tick(float dt, float speedMultiplier)
        {
            if (!IsAlive) return;

            if (_input.Left && Lane > _minLane) { Lane--; _targetLateralOffset = LaneOffsetFor(Lane); }
            if (_input.Right && Lane < _maxLane) { Lane++; _targetLateralOffset = LaneOffsetFor(Lane); }

            if (_input.Up && !_isJumping && !_isCrouching)
            {
                _isJumping = true;
                _jumpTimer = _jumpDuration;
                AudioManager.Instance?.PlayJump();
            }

            if (_input.Down && !_isCrouching && !_isJumping)
            {
                _isCrouching = true;
                _crouchTimer = _crouchDuration;
            }

            if (_isJumping) { _jumpTimer -= dt; if (_jumpTimer <= 0) _isJumping = false; }
            if (_isCrouching) { _crouchTimer -= dt; if (_crouchTimer <= 0) _isCrouching = false; }

            DistanceAlongTrack += _baseForwardSpeed * speedMultiplier * dt;
            _currentLateralOffset = Mathf.Lerp(_currentLateralOffset, _targetLateralOffset, _laneLerpSpeed * dt);

            UpdateTransform();
        }

        private void UpdateTransform()
        {
            var scale = transform.localScale;
            scale.y = _isCrouching ? _crouchScaleY : 1f;
            transform.localScale = scale;

            var basePos = _track.GetPositionWithLane(DistanceAlongTrack, _currentLateralOffset);
            transform.position = basePos;

            float jumpOffset = 0f;
            if (_isJumping)
            {
                float p = 1f - (_jumpTimer / _jumpDuration);
                jumpOffset = Mathf.Sin(p * Mathf.PI) * _jumpHeight;
            }

            if (_renderer == null) _renderer = GetComponentInChildren<Renderer>();
            if (_renderer != null)
            {
                float currentBottom = _renderer.bounds.min.y;
                transform.position += Vector3.up * (jumpOffset - currentBottom);
            }

            var tan = _track.GetTangentAtDistance(DistanceAlongTrack);
            if (tan.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(tan, Vector3.up);

            if (_groundRing != null)
                _groundRing.position = new Vector3(basePos.x, basePos.y + _ringHeightOffset, basePos.z);
        }

        private float LaneOffsetFor(int lane) => (lane - 1.5f) * _laneWidth;

        public bool IntersectsOnPath(SnakeEscapeObstacle ob, float oldDistance, float newDistance)
        {
            if (!IsAlive || ob.Lane != Lane) return false;

            float obDist = ob.DistanceAlongTrack;
            float halfWindow = ob.Depth * 0.5f + _hitboxDepth * 0.5f;

            float rawOld = Mathf.Abs(oldDistance - obDist) % _track.TotalLength;
            float rawNew = Mathf.Abs(newDistance - obDist) % _track.TotalLength;
            float dOld = Mathf.Min(rawOld, _track.TotalLength - rawOld);
            float dNew = Mathf.Min(rawNew, _track.TotalLength - rawNew);

            if (dOld > halfWindow && dNew > halfWindow) return false;

            if (_renderer == null) _renderer = GetComponentInChildren<Renderer>();
            if (_renderer == null) return false;

            var b = _renderer.bounds;
            return b.max.y >= ob.BottomWorld && b.min.y <= ob.TopWorld;
        }

        public void Kill(Transform snakeMouth = null)
        {
            if (!IsAlive) return;
            IsAlive = false;
            AudioManager.Instance?.PlayCrash();

            if (_groundRing != null) Destroy(_groundRing.gameObject);

            StartCoroutine(EatSequence(snakeMouth));
        }

        private IEnumerator EatSequence(Transform snakeMouth)
        {
            Vector3 startPos = transform.position;
            Vector3 startScale = transform.localScale;
            float duration = 0.55f;
            float t = 0f;

            var snakeScript = FindAnyObjectByType<SnakeEscapeSnake>();
            Renderer snakeRenderer = snakeScript != null ? snakeScript.GetComponentInChildren<Renderer>() : null;

            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);

                Vector3 targetPos;
                if (snakeMouth != null)
                {
                    targetPos = snakeMouth.position;
                }
                else if (snakeRenderer != null)
                {
                    Bounds sb = snakeRenderer.bounds;
                    targetPos = sb.center + snakeScript.transform.forward * (sb.extents.z * 0.6f);
                }
                else if (snakeScript != null)
                {
                    targetPos = snakeScript.transform.position + snakeScript.transform.forward * 1.5f + Vector3.up * 0.6f;
                }
                else
                {
                    targetPos = startPos - transform.forward * 3.0f + Vector3.up * 0.5f;
                }

                Vector3 arcOffset = Vector3.up * Mathf.Sin(p * Mathf.PI) * 0.7f;
                transform.position = Vector3.Lerp(startPos, targetPos, p * p) + arcOffset;
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, p);
                transform.Rotate(Vector3.forward, 720f * Time.deltaTime);
                yield return null;
            }

            gameObject.SetActive(false);
        }

        private void OnDrawGizmosSelected()
        {
            if (_renderer == null) _renderer = GetComponentInChildren<Renderer>();
            if (_renderer == null) return;

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(_renderer.bounds.center, _renderer.bounds.size);
        }
    }
}