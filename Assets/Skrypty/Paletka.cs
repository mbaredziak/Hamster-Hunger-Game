using UnityEngine;

public class Paletka : MonoBehaviour
{
    public MachanieLapka machanie;
    public Rigidbody pilka;
    public Transform cel;
    public float czasLotu = 0.9f;
    public float rozrzut = 0.4f;
    public bool tylkoPodczasMachniecia = true;

    float ostatnie = -10f;

    void OnTriggerEnter(Collider c) { Sprobuj(c); }
    void OnTriggerStay(Collider c) { Sprobuj(c); }

    void Sprobuj(Collider c)
    {
        if (pilka == null || cel == null || c.attachedRigidbody != pilka) return;
        if (Time.time - ostatnie < 0.3f) return;
        if (tylkoPodczasMachniecia && machanie != null && !machanie.Trwa) return;
        ostatnie = Time.time;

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
}
