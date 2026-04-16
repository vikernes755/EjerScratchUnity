using UnityEngine;
using TMPro;

public class TimerController : MonoBehaviour
{
    public float tiempo = 0f;
    private bool contando = true;

    public TextMeshProUGUI tiempoText;

    void Update()
    {
        if (contando)
        {
            tiempo += Time.deltaTime;

            if (tiempoText != null)
                tiempoText.text = "Tiempo: " + Mathf.FloorToInt(tiempo);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Objetivo"))
        {
            // 🔥 DETENER TIEMPO
            contando = false;

            // Mostrar tiempo final
            if (tiempoText != null)
                tiempoText.text = "FINAL: " + Mathf.FloorToInt(tiempo);

            Debug.Log("Tiempo final: " + Mathf.FloorToInt(tiempo));
        }
    }
}