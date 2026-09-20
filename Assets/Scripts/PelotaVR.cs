using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PelotaVR : MonoBehaviour
{
    [Header("A dónde vuelve la pelota")]
    public Transform puntoDePartida;

    private Rigidbody rb;
    private bool fueLanzada = false;
    private bool estaAgarrada = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Esto lo va a llamar el Pointable Unity Event Wrapper cuando te agarran
       public void CuandoTeAgarran()
    {
        Debug.Log("PELOTA: te agarraron");
        estaAgarrada = true;
    }

    public void CuandoTeSueltan()
    {
        Debug.Log("PELOTA: te soltaron. estaAgarrada era: " + estaAgarrada);
        if (estaAgarrada)
        {
            fueLanzada = true;
            Debug.Log("PELOTA: fueLanzada = true");
        }
        estaAgarrada = false;
    }
    public bool FueLanzada()
    {
        return fueLanzada;
    }

    public void ReiniciarPelota()
    {
        fueLanzada = false;
        estaAgarrada = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (puntoDePartida != null)
        {
            transform.position = puntoDePartida.position;
            transform.rotation = puntoDePartida.rotation;
        }
    }
} 