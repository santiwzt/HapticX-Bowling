using UnityEngine;

public class Canaleta : MonoBehaviour
{
    public GestorJuego gestorJuego;

    void OnTriggerEnter(Collider other)
    {
        PelotaVR pelota = other.GetComponent<PelotaVR>();
        if (pelota != null)
        {
            gestorJuego.ForzarProcesarTiro();
        }
    }
}