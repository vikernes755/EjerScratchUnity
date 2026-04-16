using UnityEngine;
using TMPro; // Para actualizar el texto de las vidas en pantalla

public class VidasJugador : MonoBehaviour
{
    [Header("Sistema de Vidas")]
    public int vidas = 3;
    private Vector3 posicionInicial;

    [Header("UI (Interfaz)")]
    public TextMeshProUGUI textoVidas;
    public GameObject panelGameOver; // Un panel de UI que diga "Game Over"

    void Start()
    {
        // 1. Guardamos la posición exacta donde el jugador empieza el nivel
        posicionInicial = transform.position;

        Time.timeScale = 1f;

        posicionInicial = transform.position;
        ActualizarUI();

        // Nos aseguramos de que la pantalla de Game Over esté oculta al inicio
        if (panelGameOver != null) panelGameOver.SetActive(false);

    
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Detectamos si lo que tocamos es un enemigo
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            PerderVida();
        }
    }

    void PerderVida()
    {
        vidas--; // Restamos la vida

        // --- EL TRUCO ESTÁ AQUÍ ---
        if (vidas < 0) vidas = 0; // Si baja de 0, lo obligamos a ser 0
                                  // --------------------------

        ActualizarUI(); // Ahora el texto mostrará 0

        if (vidas > 0)
        {
            transform.position = posicionInicial;
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
        else
        {
            // GAME OVER
            if (panelGameOver != null) panelGameOver.SetActive(true);
            Time.timeScale = 0f;
            Debug.Log("Juego Detenido en 0 vidas");
        }
    }

    void ActualizarUI()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidas;
        }
    }

    void MostrarGameOver()
    {
        Debug.Log("¡Juego Detenido!");

        // 1. Mostrar el panel de UI
        if (panelGameOver != null)
            panelGameOver.SetActive(true);

        // 2. DETENER EL TIEMPO POR COMPLETO
        Time.timeScale = 0f;

        // Opcional: Desbloquear el cursor si necesitas usar botones en el menú
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}