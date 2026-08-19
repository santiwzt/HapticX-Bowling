using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PelotaVR : MonoBehaviour
{
    [Header("A dónde vuelve la pelota")]
    public Transform puntoDePartida;

    private Rigidbody rb;
    private bool fueLanzada = false;
    private bool agarrada = false;
    private Transform manoQueLaSostiene;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (agarrada && manoQueLaSostiene != null)
        {
            transform.position = manoQueLaSostiene.position;
            transform.rotation = manoQueLaSostiene.rotation;
        }
    }

    public bool EstaLibre()
    {
        return !agarrada && !fueLanzada;
    }

    public void Agarrar(Transform mano)
    {
        agarrada = true;
        manoQueLaSostiene = mano;
        rb.isKinematic = true;
    }

    public void Soltar(Vector3 velocidadDeLaMano)
    {
        agarrada = false;
        manoQueLaSostiene = null;
        rb.isKinematic = false;
        rb.linearVelocity = velocidadDeLaMano;
        fueLanzada = true;
    }

    public bool FueLanzada()
    {
        return fueLanzada;
    }

    public void ReiniciarPelota()
    {
        fueLanzada = false;
        agarrada = false;
        manoQueLaSostiene = null;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (puntoDePartida != null)
        {
            transform.position = puntoDePartida.position;
            transform.rotation = puntoDePartida.rotation;
        }
    }
}