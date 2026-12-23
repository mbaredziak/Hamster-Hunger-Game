using Game.Composition;
using UnityEngine;

namespace Game.MiniGames.PingPong
{
    [RequireComponent(typeof(Rigidbody))]
    public class Pilka : MonoBehaviour
    {
        [Header("Paletki i serwis")]
        public Collider paletkaGracz1;
        public Collider paletkaGracz2;
        public float wysokoscSerwisu = 0.6f;
        public float minimalnaWysokosc = 0.5f;
        public bool serwisNaZmiane = true;

        [Header("Sila serwisu")]
        public float czasLadowania = 1f;
        public float czasLotuSlaby = 1.1f;
        public float czasLotuMocny = 0.45f;
        public float glebokosc = 0.6f;

        [Header("Punktacja")]
        public int punktyDoWygranej = 11;
        public float czasEkranuWyniku = 3f; // po tylu sekundach wynik trafia do GameManagera

        [Header("Fizyka")]
        public float progOdbicia = 0.1f; // ustawiany tylko na czas tej minigry

        [Header("Dźwięki")]
        public AudioSource audioSource;
        public AudioClip dzwiekWygranej;
        public AudioClip dzwiekPunktu; // opcjonalnie: dźwięk po zwykłym punkcie

        [Header("Napisy")]
        public string nazwaGracz1 = "Player 1";
        public string nazwaGracz2 = "Player 2";
        public Camera kameraGracz1;
        public Camera kameraGracz2;
        public Transform chomikGracz1;
        public Transform chomikGracz2;
        public Color kolorGracz1 = new Color(1f, 0.6f, 0.2f);
        public Color kolorGracz2 = new Color(0.4f, 0.75f, 1f);
        public float odstepEtykiety = 0.2f;

        [Header("Stare punkty serwisu (opcjonalne)")]
        public Transform serwisGracz1;
        public Transform serwisGracz2;

        Rigidbody rb;
        int serwujacy = 1;
        bool czeka;
        bool laduje;
        float moc;
        float spokoj;
        int pkt1, pkt2;
        int zwyciezca;
        Renderer[] rend1, rend2;
        float poprzedniProgOdbicia;
        bool zmienionoProg;

        // Gra uruchomiona z launchera (a nie sama scena w edytorze)
        static bool ZLaunchera => GameManager.Instance != null;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            poprzedniProgOdbicia = Physics.bounceThreshold;
            Physics.bounceThreshold = progOdbicia;
            zmienionoProg = true;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (chomikGracz1 != null) rend1 = chomikGracz1.GetComponentsInChildren<Renderer>();
            if (chomikGracz2 != null) rend2 = chomikGracz2.GetComponentsInChildren<Renderer>();
            PrzygotujSerwis();
        }

        void OnDestroy()
        {
            if (zmienionoProg) Physics.bounceThreshold = poprzedniProgOdbicia;
        }

        void Update()
        {
            // Po wygranej w trybie launchera czekamy na GameManagera, restart jest zablokowany
            if (zwyciezca != 0 && ZLaunchera) return;

            if (KlawiszR())
            {
                if (zwyciezca != 0)
                {
                    pkt1 = pkt2 = 0;
                    zwyciezca = 0;
                    serwujacy = 1;
                    if (audioSource != null) audioSource.Stop(); // zatrzymuje fanfary przy restarcie
                }
                PrzygotujSerwis();
                return;
            }
            if (zwyciezca != 0) return;

            if (czeka)
            {
                Podazaj();
                if (Trzyma(serwujacy))
                {
                    laduje = true;
                    moc = Mathf.Min(1f, moc + Time.deltaTime / Mathf.Max(0.05f, czasLadowania));
                }
                if (laduje && Puszczony(serwujacy))
                    Serwuj();
                return;
            }

            bool koniec = transform.position.y < minimalnaWysokosc;
            if (Predkosc().magnitude < 0.2f) spokoj += Time.deltaTime; else spokoj = 0f;
            if (spokoj > 2f) koniec = true;
            if (koniec) Punkt();
        }

        void Punkt()
        {
            if (StronaPilki() == 1) pkt2++; else pkt1++;

            if (pkt1 >= punktyDoWygranej) zwyciezca = 1;
            else if (pkt2 >= punktyDoWygranej) zwyciezca = 2;

            // Odtwarzanie dźwięku wygranej lub zwykłego punktu
            if (audioSource != null)
            {
                if (zwyciezca != 0 && dzwiekWygranej != null)
                    audioSource.PlayOneShot(dzwiekWygranej);
                else if (zwyciezca == 0 && dzwiekPunktu != null)
                    audioSource.PlayOneShot(dzwiekPunktu);
            }

            if (serwisNaZmiane) serwujacy = serwujacy == 1 ? 2 : 1;
            PrzygotujSerwis();

            if (zwyciezca != 0 && ZLaunchera)
                Invoke(nameof(ZglosWynik), czasEkranuWyniku);
        }

        void ZglosWynik()
        {
            // GameManager numeruje graczy od 0: gracz 1 = 0, gracz 2 = 1
            if (ZLaunchera)
                GameManager.Instance.ReportRoundResult(zwyciezca - 1);
        }

        int StronaPilki()
        {
            if (paletkaGracz1 == null || paletkaGracz2 == null) return serwujacy;
            Vector3 a = paletkaGracz1.bounds.center;
            Vector3 os = paletkaGracz2.bounds.center - a;
            Vector3 d = transform.position - a;
            os.y = 0f;
            d.y = 0f;
            float t = Vector3.Dot(d, os) / Mathf.Max(0.0001f, os.sqrMagnitude);
            return t < 0.5f ? 1 : 2;
        }

        bool Trzyma(int gracz)
        {
#if ENABLE_INPUT_SYSTEM
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k == null) return false;
            return gracz == 1 ? k.spaceKey.isPressed : (k.enterKey.isPressed || k.numpadEnterKey.isPressed);
#else
            return gracz == 1 ? Input.GetKey(KeyCode.Space) : (Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.KeypadEnter));
#endif
        }

        bool Puszczony(int gracz)
        {
#if ENABLE_INPUT_SYSTEM
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k == null) return false;
            return gracz == 1 ? k.spaceKey.wasReleasedThisFrame : (k.enterKey.wasReleasedThisFrame || k.numpadEnterKey.wasReleasedThisFrame);
#else
            return gracz == 1 ? Input.GetKeyUp(KeyCode.Space) : (Input.GetKeyUp(KeyCode.Return) || Input.GetKeyUp(KeyCode.KeypadEnter));
#endif
        }

        bool KlawiszR()
        {
#if ENABLE_INPUT_SYSTEM
            var k = UnityEngine.InputSystem.Keyboard.current;
            return k != null && k.rKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.R);
#endif
        }

        Collider PaletkaSerwujacego()
        {
            return serwujacy == 1 ? paletkaGracz1 : paletkaGracz2;
        }

        void Podazaj()
        {
            Collider p = PaletkaSerwujacego();
            Vector3 punkt;
            if (p != null)
                punkt = p.bounds.center + Vector3.up * (p.bounds.extents.y + wysokoscSerwisu);
            else
            {
                Transform t = serwujacy == 1 ? serwisGracz1 : serwisGracz2;
                if (t == null) return;
                punkt = t.position;
            }
            rb.position = punkt;
            transform.position = punkt;
        }

        Vector3 Predkosc()
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }

        void Ustaw(Vector3 v)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = v;
#else
            rb.velocity = v;
#endif
            rb.angularVelocity = Vector3.zero;
        }

        public void PrzygotujSerwis()
        {
            czeka = true;
            laduje = false;
            moc = 0f;
            spokoj = 0f;
            if (!rb.isKinematic) Ustaw(Vector3.zero);
            rb.isKinematic = true;
            Podazaj();
        }

        void Serwuj()
        {
            czeka = false;
            laduje = false;
            rb.isKinematic = false;
            Ustaw(Vector3.zero);

            Collider p = PaletkaSerwujacego();
            Paletka paletka = p != null ? p.GetComponent<Paletka>() : null;
            float m = Mathf.Max(0.15f, moc);
            moc = 0f;
            if (paletka == null || paletka.cel == null) return;

            float T = Mathf.Lerp(czasLotuSlaby, czasLotuMocny, m);
            Vector3 cel = paletka.cel.position;
            Vector3 kier = cel - rb.position;
            kier.y = 0f;
            if (kier.sqrMagnitude > 0.0001f)
                cel += kier.normalized * (m - 0.5f) * glebokosc;
            Ustaw((cel - rb.position) / T - 0.5f * Physics.gravity * T);
        }

        Rect Obszar(Camera c, int ktory)
        {
            if (c != null)
                return new Rect(c.pixelRect.x, Screen.height - c.pixelRect.yMax, c.pixelRect.width, c.pixelRect.height);
            float pol = Screen.width / 2f;
            return new Rect(ktory == 1 ? 0f : pol, 0f, pol, Screen.height);
        }

        void OnGUI()
        {
            float s = Screen.height / 1080f;
            GUIStyle duzy = Styl(50, s);
            GUIStyle sredni = Styl(28, s);
            GUIStyle maly = Styl(28, s);

            Rect o1 = Obszar(kameraGracz1, 1);
            Rect o2 = Obszar(kameraGracz2, 2);

            NapisZTlem(new Vector2(o1.center.x, o1.y + 50 * s), nazwaGracz1 + ":  " + pkt1, duzy, kolorGracz1, s);
            NapisZTlem(new Vector2(o2.center.x, o2.y + 50 * s), nazwaGracz2 + ":  " + pkt2, duzy, kolorGracz2, s);

            Etykieta(kameraGracz1, chomikGracz1, rend1, nazwaGracz1, kolorGracz1, maly, s);
            Etykieta(kameraGracz1, chomikGracz2, rend2, nazwaGracz2, kolorGracz2, maly, s);
            Etykieta(kameraGracz2, chomikGracz1, rend1, nazwaGracz1, kolorGracz1, maly, s);
            Etykieta(kameraGracz2, chomikGracz2, rend2, nazwaGracz2, kolorGracz2, maly, s);

            if (zwyciezca == 0 && czeka)
            {
                Rect obszar = serwujacy == 1 ? o1 : o2;
                string klawisz = serwujacy == 1 ? "Spację" : "Enter";
                Color kolor = serwujacy == 1 ? kolorGracz1 : kolorGracz2;
                NapisZTlem(new Vector2(obszar.center.x, obszar.y + 115 * s), "Twój serwis - przytrzymaj " + klawisz + " i puść", sredni, kolor, s);

                float w = obszar.width * 0.4f, h = 28 * s;
                Rect tlo = new Rect(obszar.x + (obszar.width - w) / 2f, obszar.yMax - h - 50 * s, w, h);
                Prostokat(new Rect(tlo.x - 8 * s, tlo.y - 48 * s, tlo.width + 16 * s, tlo.height + 56 * s), new Color(0, 0, 0, 0.55f));
                Prostokat(tlo, new Color(0.15f, 0.15f, 0.15f, 0.9f));
                Prostokat(new Rect(tlo.x + 3 * s, tlo.y + 3 * s, (tlo.width - 6 * s) * moc, tlo.height - 6 * s),
                          Color.Lerp(Color.green, Color.red, moc));
                Napis(new Rect(tlo.x, tlo.y - 42 * s, tlo.width, 36 * s), "SIŁA", sredni, Color.white, s);
            }

            if (zwyciezca != 0)
            {
                Prostokat(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, 0.6f));
                string nazwa = zwyciezca == 1 ? nazwaGracz1 : nazwaGracz2;
                Color kolor = zwyciezca == 1 ? kolorGracz1 : kolorGracz2;
                Napis(new Rect(0, Screen.height / 2f - 80 * s, Screen.width, 100 * s), "Wygrywa " + nazwa + "!", Styl(80, s), kolor, s);
                if (!ZLaunchera)
                    Napis(new Rect(0, Screen.height / 2f + 30 * s, Screen.width, 50 * s), "R - nowa gra", sredni, Color.white, s);
            }
        }

        void NapisZTlem(Vector2 srodek, string tekst, GUIStyle styl, Color kolor, float s)
        {
            Vector2 rozmiar = styl.CalcSize(new GUIContent(tekst));
            float px = 18 * s, py = 6 * s;
            Rect r = new Rect(srodek.x - rozmiar.x / 2f - px, srodek.y - rozmiar.y / 2f - py, rozmiar.x + 2 * px, rozmiar.y + 2 * py);
            Prostokat(r, new Color(0, 0, 0, 0.65f));
            Prostokat(new Rect(r.x, r.yMax - 4 * s, r.width, 4 * s), kolor);
            Napis(r, tekst, styl, kolor, s);
        }

        GUIStyle Styl(int rozmiar, float s)
        {
            GUIStyle g = new GUIStyle(GUI.skin.label);
            g.fontSize = Mathf.Max(10, (int)(rozmiar * s));
            g.fontStyle = FontStyle.Bold;
            g.alignment = TextAnchor.MiddleCenter;
            g.normal.textColor = Color.white;
            return g;
        }

        void Napis(Rect r, string tekst, GUIStyle styl, Color kolor, float s)
        {
            Color stary = GUI.color;
            GUI.color = new Color(0, 0, 0, 0.85f);
            GUI.Label(new Rect(r.x + 2 * s, r.y + 2 * s, r.width, r.height), tekst, styl);
            GUI.color = kolor;
            GUI.Label(r, tekst, styl);
            GUI.color = stary;
        }

        void Prostokat(Rect r, Color kolor)
        {
            Color stary = GUI.color;
            GUI.color = kolor;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = stary;
        }

        void Etykieta(Camera cam, Transform chomik, Renderer[] rend, string tekst, Color kolor, GUIStyle styl, float s)
        {
            if (cam == null || chomik == null || !cam.enabled) return;
            if ((cam.cullingMask & (1 << chomik.gameObject.layer)) == 0) return;

            Vector3 gora = chomik.position;
            bool jest = false;
            Bounds b = new Bounds();
            if (rend != null)
            {
                foreach (Renderer r in rend)
                {
                    if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                    if (!jest) { b = r.bounds; jest = true; }
                    else b.Encapsulate(r.bounds);
                }
            }
            if (jest) gora = new Vector3(b.center.x, b.max.y, b.center.z);

            Vector3 sp = cam.WorldToScreenPoint(gora + Vector3.up * odstepEtykiety);
            if (sp.z <= 0f || !cam.pixelRect.Contains(new Vector2(sp.x, sp.y))) return;
            NapisZTlem(new Vector2(sp.x, Screen.height - sp.y - 20 * s), tekst, styl, kolor, s);
        }
    }
}
