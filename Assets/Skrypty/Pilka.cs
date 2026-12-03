using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Pilka : MonoBehaviour
{
    public Transform serwisGracz1;
    public Transform serwisGracz2;
    public float minimalnaWysokosc = 0.5f;

    Rigidbody rb;
    int serwujacy = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Serwis();
    }

    void Update()
    {
        if (transform.position.y < minimalnaWysokosc)
        {
            serwujacy = serwujacy == 1 ? 2 : 1;
            Serwis();
        }
        if (NacisnietoR())
            Serwis();
    }

    bool NacisnietoR()
    {
#if ENABLE_INPUT_SYSTEM
        var k = UnityEngine.InputSystem.Keyboard.current;
        return k != null && k.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }

    public void Serwis()
    {
        Transform t = serwujacy == 1 ? serwisGracz1 : serwisGracz2;
        if (t == null) return;
        rb.position = t.position;
        transform.position = t.position;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector3.zero;
#else
        rb.velocity = Vector3.zero;
#endif
        rb.angularVelocity = Vector3.zero;
    }
}
