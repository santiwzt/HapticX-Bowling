using UnityEngine;

public class Canaleta : MonoBehaviour
{
    public GestorJuego gestorJuego;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("CANALETA: algo entró - " + other.name);

        PelotaVR pelota = other.GetComponent<PelotaVR>();
        if (pelota != null)
        {
            Debug.Log("CANALETA: era la pelota, forzando tiro");
            gestorJuego.ForzarProcesarTiro();
        }
    }
}