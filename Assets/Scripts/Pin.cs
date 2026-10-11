using UnityEngine;
using System.Collections;

public class Pin : MonoBehaviour
{
    [Header("Animación de reinicio (efecto 'hilo')")]
    public float alturaLevantado = 3f;
    public float velocidadAnimacion = 4f;

    [Header("Física")]
    public float masaPin = 0.4f;

    [Header("Detección de caída")]
    public float distanciaMaximaPermitida = 1.5f;

    private Rigidbody rb;
    private Collider col;
    private Vector3 posicionOriginal;
    private Quaternion rotacionOriginal;
    private bool animando = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.mass = masaPin;
        posicionOriginal = transform.position;
        rotacionOriginal = transform.rotation;
    }

    public bool EstaCaido()
    {
        bool volcado = Vector3.Dot(transform.up, Vector3.up) < 0.85f;
        bool fueraDeLugar = Vector3.Distance(transform.position, posicionOriginal) > distanciaMaximaPermitida;
        return volcado || fueraDeLugar;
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
        while (Vector3.Distance(transform.position, destino) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidadAnimacion * Time.deltaTime);
            yield return null;
        }
        transform.position = destino;
    }
}