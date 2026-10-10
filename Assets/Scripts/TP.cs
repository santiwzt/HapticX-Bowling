using UnityEngine;

public class TP : MonoBehaviour
{
    [Header("El Camera Rig completo (el objeto raíz, no la cámara sola)")]
    public Transform cameraRig;

    [Header("Dónde tiene que aparecer el jugador en la pista")]
    public Transform puntoDestino;

    public void IniciarJuego()
    {
        if (cameraRig != null && puntoDestino != null)
        {
            cameraRig.position = puntoDestino.position;
            cameraRig.rotation = puntoDestino.rotation;
        }
    }
}