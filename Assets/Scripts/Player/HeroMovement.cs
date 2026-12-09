using UnityEngine;

public class HeroMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveSpeed = 5f;

    [Header("Спрайты направлений")]
    public Sprite spriteRight;
    public Sprite spriteLeft;
    public Sprite spriteDown; // НОВОЕ: Картинка "вниз"
    public Sprite spriteUp;   // НОВОЕ: Картинка "вверх"

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(moveX, moveY);
        if (moveInput.magnitude > 1f) moveInput.Normalize();

        if (spriteRenderer != null)
        {
            // Сначала проверяем вертикальное движение (Вверх/Вниз),
            // чтобы при ходьбе по диагонали персонаж смотрел туда, куда идет
            if (moveY < 0 && spriteDown != null)
            {
                spriteRenderer.sprite = spriteDown;
            }
            else if (moveY > 0 && spriteUp != null)
            {
                spriteRenderer.sprite = spriteUp;
            }
            // Если по вертикали не идем, проверяем горизонталь
            else if (moveX > 0 && spriteRight != null)
            {
                spriteRenderer.sprite = spriteRight;
            }
            else if (moveX < 0 && spriteLeft != null)
            {
                spriteRenderer.sprite = spriteLeft;
            }
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }
}