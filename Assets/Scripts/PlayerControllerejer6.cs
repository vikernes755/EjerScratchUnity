using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController3 : MonoBehaviour
{
    private Rigidbody2D rb;
    public Animator animator;

    [Header("Movimiento y Salto")]
    public float speed = 5f;
    public float jumpForce = 8f;
    private float horizontalMove;
    private bool facingRight = true;

    [Header("Detección de Suelo")]
    public Transform feetPos;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);
    public LayerMask whatIsGround;

    [Header("Puntuación")]
    public int puntuacion = 0;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        ActualizarTextoPuntos();
    }

    void Update()
    {
        // Movimiento básico
        horizontalMove = 0;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalMove = -1;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalMove = 1;

        // Salto
        Collider2D enSuelo = Physics2D.OverlapBox(feetPos.position, groundCheckSize, 0f, whatIsGround);
        if (Keyboard.current.spaceKey.wasPressedThisFrame && enSuelo != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (horizontalMove < 0 && facingRight) Flip();
        if (horizontalMove > 0 && !facingRight) Flip();
        animator.SetFloat("speed", Mathf.Abs(horizontalMove));
    }

    void FixedUpdate() => rb.linearVelocity = new Vector2(horizontalMove * speed, rb.linearVelocity.y);

    // --- RECOLECCIÓN Y DESAPARICIÓN ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Moneda"))
        {
            puntuacion += 1;
            Destroy(collision.gameObject); // El ítem desaparece
            ActualizarTextoPuntos();
        }
        else if (collision.CompareTag("Fruta"))
        {
            puntuacion += 3;

            TimerManager timer = Object.FindFirstObjectByType<TimerManager>();
            if (timer != null) timer.SumarTiempo(5f); // Suma 5 segundos

            Destroy(collision.gameObject);

            Destroy(collision.gameObject);
            ActualizarTextoPuntos();
        }
    }

    void ActualizarTextoPuntos()
    {
        if (scoreText != null) scoreText.text = "Puntos: " + puntuacion;
    }

    void Flip() { facingRight = !facingRight; transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z); }
}