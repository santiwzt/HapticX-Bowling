using UnityEngine;
using System.Collections;

public class Pin : MonoBehaviour
{
    [Header("Animación de reinicio (efecto 'hilo')")]
    public float alturaLevantado = 3f;
    public float duracionMaximaPorTramo = 1.2f;

    [Header("Física")]
    public float masaPin = 0.4f;

    [Header("Detección de caída")]
    public float distanciaMaximaPermitida = 1.5f;
    public float alturaMinimaCaida = 0.15f;

    private Rigidbody rb;
    private Collider col;
    private Vector3 posicionOriginal;
    private Quaternion rotacionOriginal;
    private Vector3 arribaOriginal;
    private bool animando = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.mass = masaPin;
        posicionOriginal = transform.position;
        rotacionOriginal = transform.rotation;
        arribaOriginal = transform.up;
    }

    public bool EstaCaido()
    {
        bool volcado = Vector3.Dot(transform.up, arribaOriginal) < 0.95f;
        bool fueraDeLugar = Vector3.Distance(transform.position, posicionOriginal) > distanciaMaximaPermitida;
        bool muyBajo = transform.position.y < posicionOriginal.y - alturaMinimaCaida;
        return volcado || fueraDeLugar || muyBajo;
    }

    public void Reiniciar()
    {
        if (!animando)
        {
            StartCoroutine(AnimarReinicio());
        }
    }

    IEnumerator AnimarReinicio()
    {
        animando = true;
        rb.isKinematic = true;
        col.isTrigger = true;

        Vector3 posArriba = new Vector3(transform.position.x, posicionOriginal.y + alturaLevantado, transform.position.z);
        yield return MoverA(posArriba);

        Vector3 posArribaDeSuLugar = new Vector3(posicionOriginal.x, posicionOriginal.y + alturaLevantado, posicionOriginal.z);
        yield return MoverA(posArribaDeSuLugar);
        transform.rotation = rotacionOriginal;

        yield return MoverA(posicionOriginal);

        col.isTrigger = false;
        rb.isKinematic = false;
        animando = false;
    }

    IEnumerator MoverA(Vector3 destino)
    {
        Vector3 inicio = transform.position;
        float distancia = Vector3.Distance(inicio, destino);
        if (distancia < 0.01f) yield break;

        float duracion = Mathf.Min(duracionMaximaPorTramo, Mathf.Max(0.15f, distancia / 4f));
        float transcurrido = 0f;

        while (transcurrido < duracion)
        {
            transcurrido += Time.deltaTime;
            float t = Mathf.Clamp01(transcurrido / duracion);
            transform.position = Vector3.Lerp(inicio, destino, t);
            yield return null;
        }
        transform.position = destino;
    }
}