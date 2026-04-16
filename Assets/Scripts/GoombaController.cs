using UnityEngine;

public class EnemigoMovimiento : MonoBehaviour
{
    public float velocidad = 2f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Mover siempre a la izquierda
        rb.linearVelocity = new Vector2(-velocidad, rb.linearVelocity.y);
    }

    private void OnBecameInvisible()
    {
        // Se destruye cuando sale de la pantalla para no gastar memoria
        Destroy(gameObject);
    }
}