using UnityEngine;

public class CamaraSeguimiento : MonoBehaviour
{
    public Transform objetivo; // el player
    public float suavizado = 5f;

    void LateUpdate()
    {
        if (objetivo != null)
        {
            Vector3 posicionDeseada = new Vector3(objetivo.position.x, objetivo.position.y, -10f);
            transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);
        }
    }
}