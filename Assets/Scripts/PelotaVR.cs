using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class PelotaVR : MonoBehaviour
{
    [Header("A dónde vuelve la pelota")]
    public Transform puntoDePartida;

    [Header("Lanzamiento controlado")]
    public float fuerzaFija = 8f;
    public float arcoVertical = 0.15f;
    public float anguloMaximoDesvio = 12f;
    public Transform direccionRecta;

    [Header("Filtro de agarres falsos")]
    public float tiempoMinimoAgarre = 0.1f;

    private Rigidbody rb;
    private bool fueLanzada = false;
    private bool estaAgarrada = false;
    private float tiempoAgarre = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void CuandoTeAgarran()
    {
        Debug.Log("PELOTA: te agarraron");
        estaAgarrada = true;
        tiempoAgarre = Time.time;
    }

    public void CuandoTeSueltan()
    {
        Debug.Log("PELOTA: te soltaron. estaAgarrada=" + estaAgarrada);
        if (estaAgarrada)
        {
            float duracion = Time.time - tiempoAgarre;
            Debug.Log("PELOTA: duracion del agarre = " + duracion);
            if (duracion >= tiempoMinimoAgarre)
            {
                fueLanzada = true;
                Debug.Log("PELOTA: fueLanzada = true");
                StartCoroutine(LanzarControlado());
            }
            else
            {
                Debug.Log("PELOTA: agarre muy corto, se ignora");
            }
        }
        estaAgarrada = false;
    }

    private IEnumerator LanzarControlado()
    {
        yield return new WaitForFixedUpdate();

        Vector3 direccionJugador = rb.linearVelocity;
        direccionJugador.y = 0f;

        Vector3 adelante = direccionRecta != null ? direccionRecta.forward : Vector3.forward;
        adelante.y = 0f;
        adelante.Normalize();

        Vector3 direccionFinal;
        if (direccionJugador.magnitude < 0.05f)
        {
            direccionFinal = adelante;
        }
        else
        {
            direccionJugador.Normalize();

            float angulo = Vector3.SignedAngle(adelante, direccionJugador, Vector3.up);
            float anguloCorregido = Mathf.Clamp(angulo, -anguloMaximoDesvio, anguloMaximoDesvio);

            direccionFinal = Quaternion.AngleAxis(anguloCorregido, Vector3.up) * adelante;
        }

        direccionFinal.y = arcoVertical;
        direccionFinal.Normalize();

        rb.linearVelocity = direccionFinal * fuerzaFija;
        rb.angularVelocity = adelante * (fuerzaFija * 0.5f);

        Debug.Log("PELOTA: lanzada con fuerza fija = " + fuerzaFija);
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

        Debug.Log("PELOTA: reiniciada a punto de partida");
    }
}