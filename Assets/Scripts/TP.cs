using UnityEngine;

public class TP : MonoBehaviour
{
    [Header("El Camera Rig completo (el objeto raíz, no la cámara sola)")]
    public Transform cameraRig;

    [Header("Dónde tiene que aparecer el jugador en la pista")]
    public Transform puntoDestino;

    [Header("Dónde tiene que aparecer el jugador al terminar (sala de fin de juego)")]
    public Transform puntoFinJuego;

    public void IniciarJuego()
    {
        Teleportar(puntoDestino);
    }

    public void IrASalaFin()
    {
        Teleportar(puntoFinJuego);
    }

    public void JugarDeNuevo()
    {
        Teleportar(puntoDestino);
    }

    void Teleportar(Transform destino)
    {
        if (cameraRig != null && destino != null)
        {
            cameraRig.position = destino.position;
            cameraRig.rotation = destino.rotation;
        }
    }
}  