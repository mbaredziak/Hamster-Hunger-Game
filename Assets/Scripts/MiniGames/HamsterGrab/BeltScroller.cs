using UnityEngine;

namespace Game.MiniGames.HamsterGrab
{
    [RequireComponent(typeof(Renderer))]
    public class BeltScroller : MonoBehaviour
    {
        public float tileLength = 1f;
        public float direction = 1f;

        private Material material;
        private float offset;

        private void Start()
        {
            material = GetComponent<Renderer>().material;
        }

        private void Update()
        {
            var rm = HamsterGrabRound.Instance;
            if (rm == null || !rm.IsPlaying) return;

            offset += direction * rm.CurrentSpeed * Time.deltaTime / tileLength;
            offset %= 1f;
            material.mainTextureOffset = new Vector2(0f, offset);
        }
    }
}
