using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class PelotaVR : MonoBehaviour
{
    [Header("A dónde vuelve la pelota")]
    public Transform puntoDePartida;

    [Header("Lanzamiento controlado")]
    public float fuerzaFija = 8f;             // velocidad del tiro, siempre la misma, sin importar cuánta fuerza hagas
    public float arcoVertical = 0.15f;        // un empuje fijo hacia arriba, para que no sea un tiro raso pegado al piso
    public float anguloMaximoDesvio = 12f;    // grados máximos que puede desviarse del centro de la pista
    public Transform direccionRecta;          // opcional: un objeto que marque "hacia adelante" (si no se pone, usa el eje Z del mundo)

    private Rigidbody rb;
    private bool fueLanzada = false;
    private bool estaAgarrada = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void CuandoTeAgarran()
    {
        estaAgarrada = true;
    }

    public void CuandoTeSueltan()
    {
        if (estaAgarrada)
        {
            fueLanzada = true;
            StartCoroutine(LanzarControlado());
        }
        estaAgarrada = false;
    }

    private IEnumerator LanzarControlado()
    {
        // Esperamos un instante a que Meta termine de asignarle una velocidad inicial (la que usamos para sacar la dirección)
        yield return new WaitForFixedUpdate();

        Vector3 direccionJugador = rb.linearVelocity;
        direccionJugador.y = 0f; // ignoramos el componente vertical de tu gesto, lo ponemos nosotros fijo

        Vector3 adelante = direccionRecta != null ? direccionRecta.forward : Vector3.forward;
        adelante.y = 0f;
        adelante.Normalize();

        // Si apenas movió la mano (gesto muy débil), tiramos derecho por defecto
        Vector3 direccionFinal;
        if (direccionJugador.magnitude < 0.05f)
        {
            direccionFinal = adelante;
        }
        else
        {
            direccionJugador.Normalize();

            // Medimos cuánto se desvía tu tiro respecto de "derecho", y lo recortamos si es demasiado
            float angulo = Vector3.SignedAngle(adelante, direccionJugador, Vector3.up);
            float anguloCorregido = Mathf.Clamp(angulo, -anguloMaximoDesvio, anguloMaximoDesvio);

            direccionFinal = Quaternion.AngleAxis(anguloCorregido, Vector3.up) * adelante;
        }

        direccionFinal.y = arcoVertical;
        direccionFinal.Normalize();

        rb.linearVelocity = direccionFinal * fuerzaFija;
        rb.angularVelocity = adelante * (fuerzaFija * 0.5f); // la hace rodar hacia adelante de forma prolija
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