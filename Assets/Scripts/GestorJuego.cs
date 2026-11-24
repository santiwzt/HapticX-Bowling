using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GestorJuego : MonoBehaviour
{
    [Header("Referencias generales")]
    public PelotaVR pelota;
    public Transform contenedorPines;

    [Header("Puntaje total (siempre visible)")]
    public TMP_Text textoFrameActual;
    public TMP_Text textoBolaActual;
    public TMP_Text textoPuntajeActual;

    [Header("Tabla de resultado (aparece después de cada tiro)")]
    public GameObject panelResultado;
    public TMP_Text valorPinesEsteTiro;
    public TMP_Text valorPuntajeTotal;

    [Header("Panel de fin de juego")]
    public GameObject panelFinJuego;
    public TMP_Text textoPuntajeFinal;
    public TMP_Text textoRecordPersonal;

    [Header("Rendimiento (panel de fin de juego)")]
    public TMP_Text textoStrikes;
    public TMP_Text textoSpares;
    public TMP_Text textoMejorTiro;
    public TMP_Text textoPrecision;
    public TMP_Text textoRacha;

    [Header("Reglas")]
    public int totalFrames = 5;

    [Header("Tiempos")]
    public float tiempoMinimoAntesDeRevisar = 1f;
    public float umbralVelocidadQuieta = 0.15f;
    public float duracionMinimaQuieta = 0.4f;
    public float tiempoMaximoEspera = 10f;
    public float tiempoMostrarTabla = 2.5f;

    [Header("Teleport")]
    public TP tp;

    private Pin[] pines;
    private bool esperandoReinicio = false;
    private float cronometro = 0f;
    private float tiempoQuieta = 0f;

    private List<int> tirosPines = new List<int>();
    private HashSet<Pin> pinesCaidosEnEsteFrame = new HashSet<Pin>();

    private int frameActual = 1;
    private int bolaEnFrame = 1;
    private bool juegoTerminado = false;

    private int totalStrikes = 0;
    private int totalSpares = 0;
    private int mejorTiro = 0;
    private int rachaActual = 0;
    private int mejorRacha = 0;

    void Start()
    {
        pines = contenedorPines.GetComponentsInChildren<Pin>();
        Debug.Log("GESTOR: encontre " + pines.Length + " pines");
        if (panelResultado != null) panelResultado.SetActive(false);
        if (panelFinJuego != null) panelFinJuego.SetActive(false);
        ActualizarTotalSiempreVisible();
    }

    void Update()
    {
        if (juegoTerminado)
        {
            return;
        }

        if (pelota.FueLanzada() && !esperandoReinicio)
        {
            esperandoReinicio = true;
            cronometro = 0f;
            tiempoQuieta = 0f;
        }

        if (esperandoReinicio)
        {
            cronometro += Time.deltaTime;

            bool pasoTiempoMinimo = cronometro >= tiempoMinimoAntesDeRevisar;
            bool seAgotoElTiempoMaximo = cronometro >= tiempoMaximoEspera;

            if (pelota.VelocidadActual() < umbralVelocidadQuieta)
            {
                tiempoQuieta += Time.deltaTime;
            }
            else
            {
                tiempoQuieta = 0f;
            }

            bool pelotaQuietaSostenida = tiempoQuieta >= duracionMinimaQuieta;

            if ((pasoTiempoMinimo && pelotaQuietaSostenida) || seAgotoElTiempoMaximo)
            {
                ProcesarTiro();
            }
        }
    }

    void ProcesarTiro()
    {
        esperandoReinicio = false;

        int pinesNuevosCaidos = 0;
        foreach (Pin pin in pines)
        {
            if (pin.EstaCaido() && !pinesCaidosEnEsteFrame.Contains(pin))
            {
                pinesCaidosEnEsteFrame.Add(pin);
                pinesNuevosCaidos++;
            }
        }

        tirosPines.Add(pinesNuevosCaidos);
        int totalCaidosEnFrame = pinesCaidosEnEsteFrame.Count;

        if (pinesNuevosCaidos > mejorTiro)
        {
            mejorTiro = pinesNuevosCaidos;
        }

        bool resetearTodosLosPines = false;
        bool avanzarAlSiguienteFrame = false;

        if (frameActual < totalFrames)
        {
            if (bolaEnFrame == 1 && totalCaidosEnFrame == 10)
            {
                totalStrikes++;
                rachaActual++;
                if (rachaActual > mejorRacha) mejorRacha = rachaActual;
                resetearTodosLosPines = true;
                avanzarAlSiguienteFrame = true;
            }
            else if (bolaEnFrame == 2)
            {
                if (totalCaidosEnFrame == 10) totalSpares++;
                resetearTodosLosPines = true;
                avanzarAlSiguienteFrame = true;
            }
            else
            {
                rachaActual = 0;
                bolaEnFrame = 2;
            }
        }
        else
        {
            if (bolaEnFrame == 1)
            {
                if (totalCaidosEnFrame == 10)
                {
                    totalStrikes++;
                    rachaActual++;
                    if (rachaActual > mejorRacha) mejorRacha = rachaActual;
                    resetearTodosLosPines = true;
                }
                else
                {
                    rachaActual = 0;
                }
                bolaEnFrame = 2;
            }
            else if (bolaEnFrame == 2)
            {
                if (totalCaidosEnFrame == 10)
                {
                    totalSpares++;
                    resetearTodosLosPines = true;
                    bolaEnFrame = 3;
                }
                else
                {
                    juegoTerminado = true;
                }
            }
            else
            {
                juegoTerminado = true;
            }
        }

        Debug.Log("GESTOR: frameActual=" + frameActual + " bolaEnFrame=" + bolaEnFrame + " resetearTodosLosPines=" + resetearTodosLosPines + " avanzarAlSiguienteFrame=" + avanzarAlSiguienteFrame + " totalCaidosEnFrame=" + totalCaidosEnFrame);

        if (resetearTodosLosPines || avanzarAlSiguienteFrame)
        {
            foreach (Pin pin in pines)
            {
                bool caido = pin.EstaCaido();
                if (caido)
                {
                    pin.Reiniciar();
                }
            }
            pinesCaidosEnEsteFrame.Clear();
        }

        if (avanzarAlSiguienteFrame)
        {
            frameActual++;
            bolaEnFrame = 1;
        }

        MostrarTablaResultado(pinesNuevosCaidos);

        if (!juegoTerminado)
        {
            pelota.ReiniciarPelota();
            ActualizarTotalSiempreVisible();
        }
        else
        {
            MostrarPanelFinJuego();
        }
    }

    void MostrarPanelFinJuego()
    {
        int puntajeFinal = CalcularPuntajeTotal();

        int recordAnterior = PlayerPrefs.GetInt("RecordPersonal", 0);
        int recordActual = Mathf.Max(recordAnterior, puntajeFinal);
        PlayerPrefs.SetInt("RecordPersonal", recordActual);
        PlayerPrefs.Save();

        int totalPinesDerribados = 0;
        foreach (int t in tirosPines) totalPinesDerribados += t;
        float precision = totalFrames > 0 ? (totalPinesDerribados / (float)(totalFrames * 10)) * 100f : 0f;

        if (textoPuntajeFinal != null) textoPuntajeFinal.text = puntajeFinal.ToString();
        if (textoRecordPersonal != null) textoRecordPersonal.text = recordActual.ToString();
        if (textoStrikes != null) textoStrikes.text = totalStrikes.ToString();
        if (textoSpares != null) textoSpares.text = totalSpares.ToString();
        if (textoMejorTiro != null) textoMejorTiro.text = mejorTiro.ToString();
        if (textoPrecision != null) textoPrecision.text = Mathf.RoundToInt(precision) + "%";
        if (textoRacha != null) textoRacha.text = mejorRacha.ToString();

        if (panelFinJuego != null) panelFinJuego.SetActive(true);
        if (tp != null) tp.IrASalaFin();
    }

    public void IntentarReiniciarPartida()
    {
        if (juegoTerminado)
        {
            ReiniciarPartida();
        }
    }

    public void ForzarProcesarTiro()
    {
        if (!juegoTerminado && esperandoReinicio)
        {
            ProcesarTiro();
        }
    }

    void ReiniciarPartida()
    {
        juegoTerminado = false;
        frameActual = 1;
        bolaEnFrame = 1;
        tirosPines.Clear();
        pinesCaidosEnEsteFrame.Clear();
        totalStrikes = 0;
        totalSpares = 0;
        mejorTiro = 0;
        rachaActual = 0;
        mejorRacha = 0;

        foreach (Pin pin in pines)
        {
            if (pin.EstaCaido())
            {
                pin.Reiniciar();
            }
        }

        if (panelResultado != null) panelResultado.SetActive(false);
        if (panelFinJuego != null) panelFinJuego.SetActive(false);

        pelota.ReiniciarPelota();
        ActualizarTotalSiempreVisible();

        if (tp != null)
        {
            tp.JugarDeNuevo();
        }
    }

    int CalcularPuntajeTotal()
    {
        int total = 0;
        int i = 0;

        for (int frame = 0; frame < totalFrames && i < tirosPines.Count; frame++)
        {
            if (tirosPines[i] == 10)
            {
                if (i + 2 < tirosPines.Count) total += 10 + tirosPines[i + 1] + tirosPines[i + 2];
                else total += 10;
                i += 1;
            }
            else if (i + 1 < tirosPines.Count && tirosPines[i] + tirosPines[i + 1] == 10)
            {
                if (i + 2 < tirosPines.Count) total += 10 + tirosPines[i + 2];
                else total += 10;
                i += 2;
            }
            else if (i + 1 < tirosPines.Count)
            {
                total += tirosPines[i] + tirosPines[i + 1];
                i += 2;
            }
            else
            {
                total += tirosPines[i];
                i += 1;
            }
        }

        return total;
    }

    void ActualizarTotalSiempreVisible()
    {
        if (textoFrameActual != null) textoFrameActual.text = frameActual + " / " + totalFrames;
        if (textoBolaActual != null) textoBolaActual.text = bolaEnFrame.ToString();
        if (textoPuntajeActual != null) textoPuntajeActual.text = CalcularPuntajeTotal().ToString();
    }

    void MostrarTablaResultado(int pinesEsteTiro)
    {
        if (panelResultado == null) return;

        if (valorPinesEsteTiro != null) valorPinesEsteTiro.text = pinesEsteTiro.ToString();
        if (valorPuntajeTotal != null) valorPuntajeTotal.text = CalcularPuntajeTotal().ToString();

        panelResultado.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(OcultarTablaDespuesDe(tiempoMostrarTabla));
    }

    IEnumerator OcultarTablaDespuesDe(float segundos)
    {
        yield return new WaitForSeconds(segundos);
        if (panelResultado != null) panelResultado.SetActive(false);
    }
}