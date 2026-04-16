using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController1 : MonoBehaviour
{
    private Rigidbody2D rb;

    public float speed = 5f;
    private float horizontalMove;
    private bool facingRight = true;

    public Animator animator;

    // 👣 CONTADORES
    public int stepsRight = 0;
    public int stepsLeft = 0;

    public float stepDelay = 0.4f;
    private float stepTimer;

    public TextMeshProUGUI stepsText;

    // 🔥 BLOQUEO DE MOVIMIENTO
    private bool bloquearDerecha = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        horizontalMove = 0;

        // IZQUIERDA (siempre permitido)
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            horizontalMove = -1;

        // DERECHA (solo si no está bloqueado)
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            if (!bloquearDerecha)
                horizontalMove = 1;
        }

        // VOLTEAR
        if (horizontalMove < 0 && facingRight)
            FlipPlayer();

        if (horizontalMove > 0 && !facingRight)
            FlipPlayer();

        // ANIMACIÓN
        animator.SetFloat("speed", Mathf.Abs(horizontalMove));

        // 👣 CONTADOR DE PASOS
        if (horizontalMove != 0)
        {
            stepTimer += Time.deltaTime;

            if (stepTimer >= stepDelay)
            {
                if (horizontalMove > 0)
                    stepsRight++;
                else if (horizontalMove < 0)
                    stepsLeft++;

                stepTimer = 0;

                if (stepsText != null)
                {
                    stepsText.text =
                        "Derecha: " + stepsRight +
                        "\nIzquierda: " + stepsLeft;
                }
            }
        }
        else
        {
            stepTimer = 0;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalMove * speed, rb.linearVelocity.y);
    }

    void FlipPlayer()
    {
        facingRight = !facingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // 🔥 CUANDO TOCA EL OBJETIVO
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Objetivo"))
        {
            bloquearDerecha = true;

            // detener inmediatamente
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    // 🔥 CUANDO SE ALEJA DEL OBJETIVO
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Objetivo"))
        {
            bloquearDerecha = false;
        }
    }
}