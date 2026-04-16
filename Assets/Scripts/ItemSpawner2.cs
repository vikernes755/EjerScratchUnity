using UnityEngine;

public class ItemSpawner2 : MonoBehaviour
{
    [Header("Prefabs de los Ítems")]
    public GameObject monedaPrefab;
    public GameObject frutaPrefab;

    [Header("Puntos de Aparición")]
    // Arrastra aquí tus objetos "Punto1", "Punto2", etc.
    public Transform[] puntosPosibles;

    [Header("Configuración")]
    public float tiempoEntreItems = 5f; // Cada cuánto tiempo aparece uno nuevo
    private float cronometro;

    void Update()
    {
        {
            // El tiempo siempre avanza
            cronometro += Time.deltaTime;

            // Si el tiempo llega al límite, crea un objeto y REINICIA
            if (cronometro >= tiempoEntreItems)
            {
                SpawnAleatorio();
                cronometro = 0f; // <--- Esto garantiza que aparezcan indefinidamente
            }
        }

        void SpawnAleatorio()
        {
            // Verificación de seguridad
            if (puntosPosibles.Length == 0) return;

            // 1. Elegir posición al azar
            int indicePunto = Random.Range(0, puntosPosibles.Length);
            Vector3 posicionElegida = puntosPosibles[indicePunto].position;

            // 2. Elegir qué crear (50% moneda, 50% fruta)
            GameObject prefabACrear = (Random.value > 0.5f) ? monedaPrefab : frutaPrefab;

            // 3. Crear el objeto en la escena
            if (prefabACrear != null)
            {
                Instantiate(prefabACrear, posicionElegida, Quaternion.identity);
            }
        }
    }
}