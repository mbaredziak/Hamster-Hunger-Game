using UnityEngine;

namespace Game.MiniGames.PingPong
{
    public class RuchChomika : MonoBehaviour
    {
        public bool gracz2 = false;
        public Transform kamera;
        public float predkosc = 2f;
        public float zakres = 1.5f;

        Vector3 start;
        Vector3 bok;
        float przesuniecie;

        void Start()
        {
            start = transform.position;
            if (kamera == null)
            {
                Camera c = GetComponentInChildren<Camera>();
                if (c != null) kamera = c.transform;
            }
            bok = kamera != null ? kamera.right : transform.right;
            bok.y = 0f;
            if (bok.sqrMagnitude < 0.0001f) bok = Vector3.right;
            bok.Normalize();
        }

        void Update()
        {
            float kierunek = Kierunek();
            if (kierunek == 0f) return;
            przesuniecie = Mathf.Clamp(przesuniecie + kierunek * predkosc * Time.deltaTime, -zakres, zakres);
            transform.position = start + bok * przesuniecie;
        }

        float Kierunek()
        {
            bool lewo, prawo;
#if ENABLE_INPUT_SYSTEM
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k == null) return 0f;
            if (gracz2)
            {
                lewo = k.leftArrowKey.isPressed;
                prawo = k.rightArrowKey.isPressed;
            }
            else
            {
                lewo = k.aKey.isPressed;
                prawo = k.dKey.isPressed;
            }
#else
            if (gracz2)
            {
                lewo = Input.GetKey(KeyCode.LeftArrow);
                prawo = Input.GetKey(KeyCode.RightArrow);
            }
            else
            {
                lewo = Input.GetKey(KeyCode.A);
                prawo = Input.GetKey(KeyCode.D);
            }
#endif
            return (prawo ? 1f : 0f) - (lewo ? 1f : 0f);
        }
    }
}
