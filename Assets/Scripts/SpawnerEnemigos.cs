using UnityEngine;

public class SpawnerEnemigos : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject enemigoPrefab; // Arrastra aquí tu Prefab de Goomba
    public float tiempoEntreSpawn = 3f; // Segundos entre cada enemigo
    public Transform puntoAparicion; // El lugar donde nacerán

    private float cronometro;

    void Update()
    {
        // El cronómetro aumenta con el tiempo real
        cronometro += Time.deltaTime;

        // Si el cronómetro llega al tiempo definido, crea un enemigo
        if (cronometro >= tiempoEntreSpawn)
        {
            SpawnEnemigo();
            cronometro = 0f; // Reiniciamos el cronómetro
        }
    }

    void SpawnEnemigo()
    {
        if (enemigoPrefab != null && puntoAparicion != null)
        {
            // Crea una copia del prefab en la posición y rotación del puntoAparicion
            Instantiate(enemigoPrefab, puntoAparicion.position, puntoAparicion.rotation);
        }
    }
}
