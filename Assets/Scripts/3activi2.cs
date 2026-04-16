using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController2 : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Movimiento y Salto")]
    public float speed = 5f;
    public float jumpForce = 8f;
    private float horizontalMove;
    private bool facingRight = true;

    [Header("Detección de Suelo")]
    public Transform feetPos;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);
    public LayerMask whatIsGround;

    [Header("Referencias UI")]
    public Animator animator;
    public TextMeshProUGUI scoreText;

    [Header("Puntuación y Plataformas")]
    public int puntuacion = 0;
    private bool estabaEnElAire = false;
    private GameObject ultimaPlataforma = null;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        ActualizarTextoPuntos();
    }

    void Update()
    {
        // 1. Movimiento Horizontal
        horizontalMove = 0;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalMove = -1;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalMove = 1;

        // 2. Detección de Suelo
        Collider2D plataformaDebajo = Physics2D.OverlapBox(feetPos.position, groundCheckSize, 0f, whatIsGround);

        // Lógica para saber si saltamos o caímos
        if (plataformaDebajo == null && !estabaEnElAire)
            estabaEnElAire = true;

        // 3. Salto
        if (Keyboard.current.spaceKey.wasPressedThisFrame && plataformaDebajo != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // 4. Animación y Giro
        if (horizontalMove < 0 && facingRight) Flip();
        if (horizontalMove > 0 && !facingRight) Flip();
        if (animator != null) animator.SetFloat("speed", Mathf.Abs(horizontalMove));
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalMove * speed, rb.linearVelocity.y);
    }

   

    // --- PUNTOS POR PLATAFORMA (Colisión Física) ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Plataforma"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Si el contacto es desde arriba (normal.y positivo) y veníamos del aire
                if (contact.normal.y > 0.5f && estabaEnElAire)
                {
                    // Solo suma si es una plataforma distinta a la última que pisamos
                    if (collision.gameObject != ultimaPlataforma)
                    {
                        puntuacion++;
                        ActualizarTextoPuntos();
                        ultimaPlataforma = collision.gameObject;
                    }
                    estabaEnElAire = false;
                    break;
                }
            }
        }
    }

    void ActualizarTextoPuntos()
    {
        if (scoreText != null) scoreText.text = "Puntos: " + puntuacion;
    }

    void Flip()
    {
        facingRight = !facingRight;
        transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
    }

    private void OnDrawGizmos()
    {
        if (feetPos != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(feetPos.position, groundCheckSize);
        }
    }
}