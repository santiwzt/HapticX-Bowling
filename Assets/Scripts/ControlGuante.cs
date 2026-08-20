using UnityEngine;

public class ControlGuante : MonoBehaviour
{
    // Versión TEMPORAL sin conexión serial real todavía.
    // Cuando resolvamos el tema de "Api Compatibility Level" en Project Settings,
    // volvemos a la versión que usa SerialPort de verdad.

    public void EnviarCalibrar() { Debug.Log("(temporal) CALIBRAR"); }

    public void EnviarIndice() { Debug.Log("(temporal) indice"); }
    public void EnviarMayor() { Debug.Log("(temporal) mayor"); }
    public void EnviarAnular() { Debug.Log("(temporal) anular"); }
    public void EnviarMenique() { Debug.Log("(temporal) meñique"); }
    public void EnviarPulgar() { Debug.Log("(temporal) pulgar"); }

    public void EnviarExtIndice() { Debug.Log("(temporal) extIndice"); }
    public void EnviarExtMayor() { Debug.Log("(temporal) extMayor"); }
    public void EnviarExtAnular() { Debug.Log("(temporal) extAnular"); }
    public void EnviarExtMenique() { Debug.Log("(temporal) extMeñique"); }
    public void EnviarExtPulgar() { Debug.Log("(temporal) extPulgar"); }
}