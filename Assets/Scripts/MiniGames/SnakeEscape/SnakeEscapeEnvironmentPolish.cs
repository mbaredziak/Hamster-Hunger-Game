using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeEnvironmentPolish : MonoBehaviour
    {
        [Header("Pochodnie")]
        [SerializeField] private float _baseIntensity = 3.2f;
        [SerializeField] private float _flickerAmplitude = 0.7f;
        [SerializeField] private float _flickerSpeed = 7.5f;

        [Header("Mgła i klimat koloseum")]
        [SerializeField] private Color _fogColor = new Color(0.16f, 0.11f, 0.07f);
        [SerializeField] private float _fogDensity = 0.018f;

        private struct TorchData
        {
            public Light light;
            public Transform flameRoot;
            public float phase;
        }

        private readonly List<TorchData> _torches = new List<TorchData>();

        private void Start()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = _fogColor;
            RenderSettings.fogDensity = _fogDensity;

            var lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            Shader flameShader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");

            Material outerMat = CreateUnlitMat(flameShader, new Color(1f, 0.35f, 0.05f, 1f));
            Material midMat = CreateUnlitMat(flameShader, new Color(1f, 0.65f, 0.12f, 1f));
            Material tipMat = CreateUnlitMat(flameShader, new Color(1f, 0.92f, 0.45f, 1f));
            Material cupMat = CreateUnlitMat(flameShader, new Color(0.18f, 0.12f, 0.08f, 1f));

            foreach (var l in lights)
            {
                if (l.type != LightType.Point) continue;

                l.color = new Color(1f, 0.62f, 0.25f);
                l.intensity = _baseIntensity;

                var root = new GameObject("TorchFlameShape").transform;
                root.SetParent(l.transform, false);
                root.localPosition = Vector3.zero;

                CreatePart(PrimitiveType.Cylinder, "Cup", root, cupMat,
                    new Vector3(0f, -0.08f, 0f), new Vector3(0.28f, 0.06f, 0.28f));

                CreatePart(PrimitiveType.Sphere, "FlameOuter", root, outerMat,
                    new Vector3(0f, 0.04f, 0f), new Vector3(0.24f, 0.28f, 0.24f));

                CreatePart(PrimitiveType.Sphere, "FlameMid", root, midMat,
                    new Vector3(0f, 0.14f, 0f), new Vector3(0.16f, 0.26f, 0.16f));

                CreatePart(PrimitiveType.Sphere, "FlameTip", root, tipMat,
                    new Vector3(0f, 0.25f, 0f), new Vector3(0.08f, 0.20f, 0.08f));

                _torches.Add(new TorchData
                {
                    light = l,
                    flameRoot = root,
                    phase = Random.Range(0f, 100f)
                });
            }
        }

        private Material CreateUnlitMat(Shader shader, Color color)
        {
            var mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            return mat;
        }

        private void CreatePart(PrimitiveType type, string partName, Transform parent, Material mat, Vector3 localPos, Vector3 localScale)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = partName;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;

            var rend = go.GetComponent<Renderer>();
            rend.shadowCastingMode = ShadowCastingMode.Off;
            rend.receiveShadows = false;
            rend.material = mat;
        }

        private void Update()
        {
            float t = Time.time * _flickerSpeed;

            for (int i = 0; i < _torches.Count; i++)
            {
                var td = _torches[i];
                if (td.light == null) continue;

                float wave = Mathf.PerlinNoise(td.phase, t) * 2f - 1f;
                td.light.intensity = _baseIntensity + wave * _flickerAmplitude;

                if (td.flameRoot != null)
                {
                    float sx = 1f + wave * 0.12f;
                    float sy = 1f + wave * 0.22f;
                    td.flameRoot.localScale = new Vector3(sx, sy, sx);
                }
            }
        }
    }
}