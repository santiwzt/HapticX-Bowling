using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable))]
public class BotonReinicio : MonoBehaviour
{
    public GestorJuego gestorJuego;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable interactuable;

    void Awake()
    {
        interactuable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
    }

    void OnEnable()
    {
        interactuable.selectEntered.AddListener(CuandoLoTocan);
    }

    void OnDisable()
    {
        interactuable.selectEntered.RemoveListener(CuandoLoTocan);
    }

    void CuandoLoTocan(SelectEnterEventArgs args)
    {
        if (gestorJuego != null)
        {
            gestorJuego.IntentarReiniciarPartida();
        }
    }
}