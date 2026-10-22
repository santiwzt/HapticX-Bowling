using UnityEngine;
using System.IO.Ports;

public class ControlGuante : MonoBehaviour
{
    public string puertoCom = "COM5";
    public int baudios = 9600;

    [Header("Pelota (para detectar cuando se suelta)")]
    public PelotaVR pelota;

    private SerialPort puerto;
    private bool pelotaEstabaLanzada = false;

    void Start()
    {
        try
        {
            puerto = new SerialPort(puertoCom, baudios);
            puerto.NewLine = "\n";
            puerto.Open();
            Debug.Log("Puerto " + puertoCom + " abierto correctamente.");
        }
        catch (System.Exception e)
        {
            Debug.LogError("No se pudo abrir el puerto: " + e.Message);
        }

        // PRUEBA: manda "indice" cada 5 segundos, hardcodeado
        InvokeRepeating(nameof(EnviarIndice), 5f, 5f);
    }

    void Update()
    {
        if (pelota == null) return;

        bool lanzadaAhora = pelota.FueLanzada();
        if (lanzadaAhora && !pelotaEstabaLanzada)
        {
            AbrirMano();
        }
        pelotaEstabaLanzada = lanzadaAhora;
    }

    void AbrirMano()
    {
        EnviarExtIndice();
        EnviarExtMayor();
        EnviarExtAnular();
        EnviarExtMenique();
        EnviarExtPulgar();
    }

    public void EnviarCalibrar() { EnviarComando("calibrar"); }
    public void EnviarIndice() { EnviarComando("indice"); }
    public void EnviarMayor() { EnviarComando("mayor"); }
    public void EnviarAnular() { EnviarComando("anular"); }
    public void EnviarMenique() { EnviarComando("meñique"); }
    public void EnviarPulgar() { EnviarComando("pulgar"); }
    public void EnviarExtIndice() { EnviarComando("extIndice"); }
    public void EnviarExtMayor() { EnviarComando("extMayor"); }
    public void EnviarExtAnular() { EnviarComando("extAnular"); }
    public void EnviarExtMenique() { EnviarComando("extMeñique"); }
    public void EnviarExtPulgar() { EnviarComando("extPulgar"); }

    void EnviarComando(string comando)
    {
        if (puerto != null && puerto.IsOpen)
        {
            puerto.Write(comando + "\n");
            Debug.Log("Enviado: " + comando);
        }
        else
        {
            Debug.LogWarning("El puerto no está abierto, no se pudo enviar: " + comando);
        }
    }

    void OnApplicationQuit()
    {
        if (puerto != null && puerto.IsOpen) puerto.Close();
    }
}