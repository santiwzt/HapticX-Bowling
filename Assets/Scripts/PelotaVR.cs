using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Rigidbody))]
public class PelotaVR : MonoBehaviour
{
    [Header("A dónde vuelve la pelota")]
    public Transform puntoDePartida;

    private Rigidbody rb;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable agarrable;
    private bool fueLanzada = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        agarrable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
    }

    void OnEnable()
    {
        agarrable.selectExited += CuandoSeSuelta;
    }

    void OnDisable()
    {
        agarrable.selectExited -= CuandoSeSuelta;
    }

    void CuandoSeSuelta(SelectExitEventArgs args)
    {
        fueLanzada = true;
    }

    public bool FueLanzada()
    {
        return fueLanzada;
    }

    public void ReiniciarPelota()
    {
        fueLanzada = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (puntoDePartida != null)
        {
            transform.position = puntoDePartida.position;
            transform.rotation = puntoDePartida.rotation;
        }
    }
}