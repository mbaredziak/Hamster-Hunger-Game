using System.Collections;
using UnityEngine;

namespace Game.MiniGames.PingPong
{
    public class MachanieLapka : MonoBehaviour
    {
        public bool sterowanieGracza = true;
        public bool gracz2 = false;
        public Vector3 osObrotu = new Vector3(0, 0, 1);
        public float kat = 70f;
        public float czasMachniecia = 0.25f;

        public bool Trwa => trwa;

        Quaternion poczatek;
        bool trwa;

        void Start()
        {
            poczatek = transform.localRotation;
        }

        void Update()
        {
            if (sterowanieGracza && Nacisniete())
                Machnij();
        }

        public void Machnij()
        {
            if (!trwa)
                StartCoroutine(Ruch());
        }

        bool Nacisniete()
        {
#if ENABLE_INPUT_SYSTEM
            var k = UnityEngine.InputSystem.Keyboard.current;
            var m = UnityEngine.InputSystem.Mouse.current;
            if (gracz2)
                return k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame);
            return (k != null && k.spaceKey.wasPressedThisFrame) || (m != null && m.leftButton.wasPressedThisFrame);
#else
            if (gracz2)
                return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
            return Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
#endif
        }

        IEnumerator Ruch()
        {
            trwa = true;
            float pol = Mathf.Max(0.01f, czasMachniecia / 2f);
            for (float t = 0; t < 1f; t += Time.deltaTime / pol)
            {
                transform.localRotation = poczatek * Quaternion.AngleAxis(kat * Mathf.Sin(t * Mathf.PI / 2f), osObrotu);
                yield return null;
            }
            for (float t = 0; t < 1f; t += Time.deltaTime / pol)
            {
                transform.localRotation = poczatek * Quaternion.AngleAxis(kat * Mathf.Cos(t * Mathf.PI / 2f), osObrotu);
                yield return null;
            }
            transform.localRotation = poczatek;
            trwa = false;
        }
    }
}
