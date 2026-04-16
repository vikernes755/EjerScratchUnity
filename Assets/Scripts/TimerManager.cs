using UnityEngine;
using TMPro;

public class TimerManager : MonoBehaviour
{
    [Header("Configuración")]
    public float tiempoRestante = 30f;
    public TextMeshProUGUI timerText;
    public GameObject panelGameOver; // Tu letrero de "Perdiste"

    private bool juegoTerminado = false;

    void Start()
    {
        // Aseguramos que el tiempo corra al empezar
        Time.timeScale = 1f;
        if (panelGameOver != null) panelGameOver.SetActive(false);
    }

    void Update()
    {
        if (juegoTerminado) return;

        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;
            ActualizarUI();
        }
        else
        {
            tiempoRestante = 0;
            ActualizarUI();
            EjecutarGameOver();
        }
    }

    void ActualizarUI()
    {
        if (timerText != null)
            timerText.text = "Tiempo: " + Mathf.FloorToInt(tiempoRestante).ToString();
    }

    public void SumarTiempo(float cantidad)
    {
        if (!juegoTerminado) tiempoRestante += cantidad;
    }

    void EjecutarGameOver()
    {
        juegoTerminado = true;

        // 1. Mostrar el letrero
        if (panelGameOver != null) panelGameOver.SetActive(true);

        // 2. Detener todo el juego (física, animaciones, cronómetros)
        Time.timeScale = 0f;

        Debug.Log("¡Juego Detenido! Tiempo en 0.");
    }
}