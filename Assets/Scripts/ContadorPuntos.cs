using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Prefabs de los Ítems")]
    public GameObject monedaPrefab; // Arrastra tu prefab de moneda
    public GameObject frutaPrefab;  // Arrastra tu prefab de fruta

    [Header("Puntos de Aparición")]
    // Crea varios objetos vacíos en la escena donde quieres que aparezcan
    // y arrástralos a esta lista en el Inspector.
    public Transform[] puntosPosibles;

    [Header("Configuración")]
    public float tiempoEntreItems = 5f; // Segundos entre cada aparición
    private float cronometro;

    void Update()
    {
        // El cronómetro corre indefinidamente
        cronometro += Time.deltaTime;

        if (cronometro >= tiempoEntreItems)
        {
            SpawnAleatorio();
            cronometro = 0f; // Reiniciamos el cronómetro para el siguiente ítem
        }
    }

    void SpawnAleatorio()
    {
        // Si no hay puntos definidos, no hacemos nada
        if (puntosPosibles.Length == 0) return;

        // 1. Elegir un punto al azar de la lista
        int indicePunto = Random.Range(0, puntosPosibles.Length);
        Vector3 posicionElegida = puntosPosibles[indicePunto].position;

        // 2. Elegir qué ítem crear (50% de probabilidad)
        GameObject prefabACrear;
        if (Random.value > 0.5f)
        {
            prefabACrear = monedaPrefab;
        }
        else
        {
            prefabACrear = frutaPrefab;
        }

        // 3. Crear el ítem en la posición elegida
        if (prefabACrear != null)
        {
            Instantiate(prefabACrear, posicionElegida, Quaternion.identity);
        }
    }
}