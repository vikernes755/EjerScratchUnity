using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de niveles o reiniciar

public class MenuManager : MonoBehaviour
{
    public void ReiniciarJuego()
    {
        // 1. IMPORTANTE: Devolver el tiempo a la normalidad (1) 
        // Si no haces esto, el juego seguirá congelado al reiniciar.
        Time.timeScale = 1f;

        // 2. Recargar la escena actual
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}