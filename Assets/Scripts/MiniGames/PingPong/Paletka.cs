using UnityEngine;

namespace Game.MiniGames.PingPong
{
    public class Paletka : MonoBehaviour
    {
        public MachanieLapka machanie;
        public Rigidbody pilka;
        public Transform cel;
        public float czasLotu = 0.6f;
        public float rozrzut = 0.4f;
        public bool tylkoPodczasMachniecia = false;

        [Header("Strefa odbicia")]
        public float zasiegPoziomy = 0.7f;
        public float zasiegPionowy = 1.2f;

        [Header("Dźwięk")]
        public AudioSource audioSource;
        public AudioClip dzwiekOdbicia;

        float ostatnie = -10f;
        Collider col;

        void Start()
        {
            col = GetComponent<Collider>();
        
            // Jeśli nie przypiszesz AudioSource ręcznie w Inspektorze, skrypt pobierze go z tego samego obiektu
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
        }

        Vector3 Srodek()
        {
            return col != null ? col.bounds.center : transform.position;
        }

        void Update()
        {
            if (pilka == null || cel == null || pilka.isKinematic) return;
            Vector3 d = pilka.position - Srodek();
            float pion = Mathf.Abs(d.y);
            d.y = 0f;
            if (d.magnitude > zasiegPoziomy || pion > zasiegPionowy) return;

            Vector3 doMnie = Srodek() - cel.position;
            doMnie.y = 0f;
            Vector3 v = Predkosc();
            v.y = 0f;
            if (Vector3.Dot(v, doMnie) <= 0f) return;

            Odbij();
        }

        void OnTriggerEnter(Collider c) { Sprobuj(c); }
        void OnTriggerStay(Collider c) { Sprobuj(c); }

        void Sprobuj(Collider c)
        {
            if (pilka == null || cel == null || c.attachedRigidbody != pilka || pilka.isKinematic) return;
            Odbij();
        }

        void Odbij()
        {
            if (Time.time - ostatnie < 0.3f) return;
            if (tylkoPodczasMachniecia && machanie != null && !machanie.Trwa) return;
            ostatnie = Time.time;

            // Odtworzenie dźwięku odbicia
            if (audioSource != null && dzwiekOdbicia != null)
            {
                audioSource.PlayOneShot(dzwiekOdbicia);
            }

            Vector3 punkt = cel.position + new Vector3(Random.Range(-rozrzut, rozrzut), 0f, Random.Range(-rozrzut, rozrzut));
            float T = Mathf.Max(0.2f, czasLotu);
            Vector3 v = (punkt - pilka.position) / T - 0.5f * Physics.gravity * T;
#if UNITY_6000_0_OR_NEWER
            pilka.linearVelocity = v;
#else
            pilka.velocity = v;
#endif
            pilka.angularVelocity = Vector3.zero;
        }

        Vector3 Predkosc()
        {
#if UNITY_6000_0_OR_NEWER
            return pilka.linearVelocity;
#else
            return pilka.velocity;
#endif
        }

        void OnDrawGizmosSelected()
        {
            Collider c = GetComponent<Collider>();
            Vector3 s = c != null ? c.bounds.center : transform.position;
            Gizmos.color = new Color(0f, 1f, 0f, 0.35f);
            Gizmos.DrawWireCube(s, new Vector3(zasiegPoziomy * 2f, zasiegPionowy * 2f, zasiegPoziomy * 2f));
        }
    }
}
