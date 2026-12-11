using UnityEngine;
using UnityEngine.Rendering;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeEscapeColosseum : MonoBehaviour
    {
        [SerializeField] private SplineTrack _track;
        [SerializeField] private float _trackRadius = 24f;
        [SerializeField] private float _trackWidth = 6.5f;
        [SerializeField] private float _wallHeight = 5.5f;
        [SerializeField] private int _segments = 128;
        [SerializeField] private int _archCount = 16;

        [SerializeField] private Color _floorColor = new Color(0.28f, 0.24f, 0.20f);
        [SerializeField] private Color _wallColor = new Color(0.38f, 0.32f, 0.26f);
        [SerializeField] private Color _stoneTrimColor = new Color(0.22f, 0.19f, 0.16f);
        [SerializeField] private Color _torchLightColor = new Color(1f, 0.55f, 0.15f);
        [SerializeField] private Color _fogColor = new Color(0.08f, 0.06f, 0.05f);

        private const string ROOT_NAME = "Labyrinth_Generated";

        [ContextMenu("Build Labyrinth")]
        public void Build()
        {
            if (_track == null) return;

            var old = transform.Find(ROOT_NAME);
            if (old != null) DestroyImmediate(old.gameObject);

            var root = new GameObject(ROOT_NAME);
            root.transform.SetParent(transform);
            root.transform.localPosition = Vector3.zero;

            SetupAtmosphere();
            BuildTrackWaypoints();
            BuildFloorAndCeiling(root.transform);

            float innerR = _trackRadius - _trackWidth * 0.5f;
            float outerR = _trackRadius + _trackWidth * 0.5f;
            BuildWall(root.transform, innerR, "InnerWall");
            BuildWall(root.transform, outerR, "OuterWall");

            BuildDecorations(root.transform, innerR, outerR);
        }

        private void Start()
        {
            if (transform.Find(ROOT_NAME) == null) Build();
        }

        private void SetupAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = _fogColor;
            RenderSettings.fogDensity = 0.032f;
            RenderSettings.ambientLight = new Color(0.18f, 0.15f, 0.14f);
        }

        private void BuildTrackWaypoints()
        {
            for (int i = _track.transform.childCount - 1; i >= 0; i--)
            {
                var c = _track.transform.GetChild(i);
                if (c.name.StartsWith("Waypoint_")) DestroyImmediate(c.gameObject);
            }

            int waypointCount = 64;
            for (int i = 0; i < waypointCount; i++)
            {
                float a = i * Mathf.PI * 2f / waypointCount;
                var c = new GameObject($"Waypoint_{i:00}");
                c.transform.SetParent(_track.transform);
                c.transform.localPosition = new Vector3(Mathf.Cos(a) * _trackRadius, 0, Mathf.Sin(a) * _trackRadius);
            }
            _track.BuildCache();
        }

        private void BuildFloorAndCeiling(Transform parent)
        {
            float r = _trackRadius + _trackWidth * 0.5f + 1.5f;
            var floorMat = MakeMat(_floorColor, "FloorMat", 0.1f);
            var ceilMat = MakeMat(_stoneTrimColor, "CeilingMat", 0.05f);

            CreateDisk(parent, "Floor", new Vector3(0, -0.25f, 0), r, 0.5f, floorMat);
            CreateDisk(parent, "Ceiling", new Vector3(0, _wallHeight + 0.25f, 0), r, 0.5f, ceilMat);

            float dividerR = _trackRadius;
            var dividerMat = MakeMat(_stoneTrimColor, "DividerMat", 0.1f);
            for (int i = 0; i < _segments; i++)
            {
                float a = i * Mathf.PI * 2f / _segments;
                var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
                line.name = "LaneDivider";
                line.transform.SetParent(parent);
                line.transform.position = new Vector3(Mathf.Cos(a) * dividerR, 0.01f, Mathf.Sin(a) * dividerR);
                line.transform.rotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0);
                line.transform.localScale = new Vector3(0.15f, 0.02f, (2f * Mathf.PI * dividerR / _segments) * 0.6f);
                DestroyImmediate(line.GetComponent<Collider>());
                line.GetComponent<Renderer>().sharedMaterial = dividerMat;
            }
        }

        private void CreateDisk(Transform parent, string name, Vector3 pos, float radius, float height, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(radius * 2f, height, radius * 2f);
            DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private void BuildDecorations(Transform parent, float innerR, float outerR)
        {
            var decoRoot = new GameObject("Decorations");
            decoRoot.transform.SetParent(parent);

            var trimMat = MakeMat(_stoneTrimColor, "TrimMat", 0.15f);
            var woodMat = MakeMat(new Color(0.25f, 0.12f, 0.05f), "WoodMat", 0.05f);
            var fireMat = MakeMat(_torchLightColor * 2f, "FireMat", 0.8f);

            for (int i = 0; i < _archCount; i++)
            {
                float a = i * Mathf.PI * 2f / _archCount;
                Vector3 radial = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                Quaternion rot = Quaternion.LookRotation(new Vector3(-radial.z, 0, radial.x), Vector3.up);

                BuildPillar(decoRoot.transform, radial * (innerR - 0.12f), rot, trimMat);
                BuildPillar(decoRoot.transform, radial * (outerR + 0.12f), rot, trimMat);

                var archBeam = GameObject.CreatePrimitive(PrimitiveType.Cube);
                archBeam.name = "ArchBeam";
                archBeam.transform.SetParent(decoRoot.transform);
                archBeam.transform.position = radial * _trackRadius + Vector3.up * (_wallHeight - 0.35f);
                archBeam.transform.rotation = rot;
                archBeam.transform.localScale = new Vector3(_trackWidth + 0.4f, 0.7f, 0.6f);
                DestroyImmediate(archBeam.GetComponent<Collider>());
                archBeam.GetComponent<Renderer>().sharedMaterial = trimMat;

                var leftCorner = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leftCorner.transform.SetParent(decoRoot.transform);
                leftCorner.transform.position = radial * (innerR + 0.45f) + Vector3.up * (_wallHeight - 0.8f);
                leftCorner.transform.rotation = rot * Quaternion.Euler(0, 0, -35f);
                leftCorner.transform.localScale = new Vector3(1.1f, 0.4f, 0.55f);
                DestroyImmediate(leftCorner.GetComponent<Collider>());
                leftCorner.GetComponent<Renderer>().sharedMaterial = trimMat;

                var rightCorner = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rightCorner.transform.SetParent(decoRoot.transform);
                rightCorner.transform.position = radial * (outerR - 0.45f) + Vector3.up * (_wallHeight - 0.8f);
                rightCorner.transform.rotation = rot * Quaternion.Euler(0, 0, 35f);
                rightCorner.transform.localScale = new Vector3(1.1f, 0.4f, 0.55f);
                DestroyImmediate(rightCorner.GetComponent<Collider>());
                rightCorner.GetComponent<Renderer>().sharedMaterial = trimMat;

                if (i % 2 == 0)
                {
                    bool onInner = (i / 2) % 2 == 0;
                    float torchR = onInner ? innerR + 0.25f : outerR - 0.25f;
                    Vector3 inwardDir = onInner ? radial : -radial;
                    BuildTorch(decoRoot.transform, radial * torchR + Vector3.up * 2.8f, inwardDir, woodMat, fireMat);
                }
            }
        }

        private void BuildPillar(Transform parent, Vector3 basePos, Quaternion rot, Material mat)
        {
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "Column";
            pillar.transform.SetParent(parent);
            pillar.transform.position = basePos + Vector3.up * (_wallHeight * 0.5f);
            pillar.transform.rotation = rot;
            pillar.transform.localScale = new Vector3(0.55f, _wallHeight * 0.5f, 0.55f);
            DestroyImmediate(pillar.GetComponent<Collider>());
            pillar.GetComponent<Renderer>().sharedMaterial = mat;

            var baseBlock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseBlock.transform.SetParent(parent);
            baseBlock.transform.position = basePos + Vector3.up * 0.22f;
            baseBlock.transform.rotation = rot;
            baseBlock.transform.localScale = new Vector3(0.68f, 0.44f, 0.68f);
            DestroyImmediate(baseBlock.GetComponent<Collider>());
            baseBlock.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private void BuildTorch(Transform parent, Vector3 pos, Vector3 inwardDir, Material woodMat, Material fireMat)
        {
            var holder = new GameObject("Torch");
            holder.transform.SetParent(parent);
            holder.transform.position = pos;

            var stick = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stick.transform.SetParent(holder.transform);
            stick.transform.localPosition = Vector3.zero;
            stick.transform.rotation = Quaternion.LookRotation(inwardDir) * Quaternion.Euler(65f, 0, 0);
            stick.transform.localScale = new Vector3(0.1f, 0.4f, 0.1f);
            DestroyImmediate(stick.GetComponent<Collider>());
            stick.GetComponent<Renderer>().sharedMaterial = woodMat;

            Vector3 tipPos = pos + inwardDir * 0.35f + Vector3.up * 0.25f;

            var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flame.transform.SetParent(holder.transform);
            flame.transform.position = tipPos;
            flame.transform.localScale = new Vector3(0.25f, 0.35f, 0.25f);
            DestroyImmediate(flame.GetComponent<Collider>());
            flame.GetComponent<Renderer>().sharedMaterial = fireMat;

            var lightGo = new GameObject("TorchLight");
            lightGo.transform.SetParent(holder.transform);
            lightGo.transform.position = tipPos + inwardDir * 0.2f;
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = _torchLightColor;
            light.intensity = 3.5f;
            light.range = 12f;
        }

        private void BuildWall(Transform parent, float radius, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            var mf = go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = MakeMat(_wallColor, $"{name}Mat", 0.05f);
            mf.sharedMesh = GenerateWallDoubleSided(radius, _wallHeight, _segments);
        }

        private Mesh GenerateWallDoubleSided(float radius, float height, int segments)
        {
            var mesh = new Mesh { name = "WallMesh" };
            int vCount = (segments + 1) * 2;
            var verts = new Vector3[vCount * 2];
            var uvs = new Vector2[vCount * 2];
            var tris = new int[segments * 12];

            for (int i = 0; i <= segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                Vector3 radial = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                Vector3 bottom = radial * radius;
                Vector3 top = bottom + Vector3.up * height;
                float u = (float)i / segments * 12f;

                verts[i * 2] = bottom;
                verts[i * 2 + 1] = top;
                uvs[i * 2] = new Vector2(u, 0);
                uvs[i * 2 + 1] = new Vector2(u, 1);

                verts[vCount + i * 2] = bottom;
                verts[vCount + i * 2 + 1] = top;
                uvs[vCount + i * 2] = new Vector2(u, 0);
                uvs[vCount + i * 2 + 1] = new Vector2(u, 1);
            }

            for (int i = 0; i < segments; i++)
            {
                int b0 = i * 2, t0 = i * 2 + 1, b1 = (i + 1) * 2, t1 = (i + 1) * 2 + 1;
                tris[i * 6 + 0] = b0; tris[i * 6 + 1] = t1; tris[i * 6 + 2] = t0;
                tris[i * 6 + 3] = b0; tris[i * 6 + 4] = b1; tris[i * 6 + 5] = t1;

                int bb0 = vCount + b0, bt0 = vCount + t0, bb1 = vCount + b1, bt1 = vCount + t1;
                int offset = segments * 6 + i * 6;
                tris[offset + 0] = bb0; tris[offset + 1] = bt0; tris[offset + 2] = bt1;
                tris[offset + 3] = bb0; tris[offset + 4] = bt1; tris[offset + 5] = bb1;
            }

            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private Material MakeMat(Color c, string name, float smoothness)
        {
            Shader sh = GraphicsSettings.currentRenderPipeline != null
                ? GraphicsSettings.currentRenderPipeline.defaultShader
                : (Shader.Find("Standard") ?? Shader.Find("Unlit/Color"));

            var m = new Material(sh) { name = name };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            else m.color = c;

            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            else if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);

            return m;
        }
    }
}