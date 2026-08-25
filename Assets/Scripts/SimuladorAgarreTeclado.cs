using UnityEngine;

// Script de PRUEBA, solo para usar en casa sin el Quest.
// Simula agarrar y tirar la pelota con el teclado, para poder probar
// pines/frames/puntaje sin necesitar hand-tracking real.
public class SimuladorAgarreTeclado : MonoBehaviour
{
    [Header("Punto que simula la posición de la mano")]
    public Transform manoSimulada;

    [Header("Fuerza del lanzamiento simulado")]
    public float fuerzaLanzamiento = 6f;
    public float velocidadMovimiento = 2f;

    private PelotaVR objetoAgarrado = null;

    void Update()
    {
        // G = "cerrar el puño" y agarrar la pelota más cercana libre
        if (Input.GetKeyDown(KeyCode.G) && objetoAgarrado == null)
        {
            PelotaVR[] pelotas = FindObjectsOfType<PelotaVR>();
            foreach (PelotaVR pelota in pelotas)
            {
                if (pelota.EstaLibre())
                {
                    objetoAgarrado = pelota;
                    objetoAgarrado.Agarrar(manoSimulada);
                    break;
                }
            }
        }

        // Mientras la tenés agarrada, moverla con flechas izq/der simula el brazo
        if (objetoAgarrado != null)
        {
            float horizontal = Input.GetAxis("Horizontal");
            manoSimulada.position += new Vector3(horizontal, 0, 0) * velocidadMovimiento * Time.deltaTime;
        }

        // H = "abrir la mano" y soltar/lanzar
        if (Input.GetKeyDown(KeyCode.H) && objetoAgarrado != null)
        {
            Vector3 velocidadTiro = manoSimulada.forward * fuerzaLanzamiento;
            objetoAgarrado.Soltar(velocidadTiro);
            objetoAgarrado = null;
        }
    }
}