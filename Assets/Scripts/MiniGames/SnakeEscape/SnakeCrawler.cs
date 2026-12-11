using System.Collections.Generic;
using UnityEngine;

namespace Game.MiniGames.SnakeEscape
{
    public class SnakeCrawler : MonoBehaviour
    {
        public Transform rootBone;
        public float frequency = 1.8f;
        public float amplitude = 22f;
        public float tailAmplitude = 1.4f;
        public float headAmplitude = 0.25f;
        public float phasePerBone = 0.6f;
        public float baseScrollSpeed = 5f;
        public float maxMultiplier = 3f;
        public float speedMultiplier = 1f;

        private readonly List<Transform> chain = new List<Transform>();
        private Quaternion[] restRotations;
        private Vector3[] localAxes;
        private float phase;

        void Start()
        {
            if (rootBone == null)
            {
                Debug.LogError("SnakeCrawler: use Root Bone (Bone_00).", this);
                enabled = false;
                return;
            }

            Transform t = rootBone;
            while (t != null)
            {
                chain.Add(t);
                t = t.childCount > 0 ? t.GetChild(0) : null;
            }

            restRotations = new Quaternion[chain.Count];
            localAxes = new Vector3[chain.Count];
            for (int i = 0; i < chain.Count; i++)
            {
                restRotations[i] = chain[i].localRotation;
                localAxes[i] = Quaternion.Inverse(chain[i].rotation) * transform.up;
            }
        }

        void LateUpdate()
        {
            phase += Time.deltaTime * frequency * speedMultiplier * Mathf.PI * 2f;

            int last = Mathf.Max(1, chain.Count - 1);
            for (int i = 0; i < chain.Count; i++)
            {
                float k = (float)i / last;
                float amp = amplitude * Mathf.Lerp(tailAmplitude, headAmplitude, k);
                float angle = Mathf.Sin(phase - i * phasePerBone) * amp;
                chain[i].localRotation = restRotations[i] * Quaternion.AngleAxis(angle, localAxes[i]);
            }
        }

        public void SetGameSpeed(float scrollSpeed)
        {
            speedMultiplier = Mathf.Clamp(scrollSpeed / baseScrollSpeed, 0.2f, maxMultiplier);
        }
    }
}
