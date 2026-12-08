using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public double health;
    [Range(0, 10f)] public float speed;
    
    [Header("Рывок (Dash)")]
    public float dashStartTime;
    public float dashSpeed;
    public float dashDuration;
    private float dashCooldown;

    [Header("Ссылки")]
    public Animator animator;
    public GameObject respawnPoint;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private float shootCooldown;
    private bool isDashing = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Отключаем гравитацию для вида сверху
        if (rb != null) rb.gravityScale = 0f;
        dashCooldown = 0f;
        shootCooldown = 0f;
    }

    void Update()
    {
        Debug.Log("Ввод: " + Input.GetAxisRaw("Horizontal"));
        // 1. Чтение ввода
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (moveInput.magnitude > 1f) moveInput.Normalize();

        // 2. Анимация движения (с проверкой, чтобы не было ошибок)
        if (animator != null)
            animator.SetFloat("Move", moveInput.magnitude);

        // 3. Логика стрельбы / магии
        if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) && shootCooldown <= 0)
        {
            StartCoroutine(AnimationCorutine());
            shootCooldown = 0.8f;
        }
        shootCooldown -= Time.deltaTime;

        // 4. Смерть
        if (health <= 0)
            Death();

        // 5. Рывок
        dashCooldown -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.LeftShift))
            Dash();
    }

    private void FixedUpdate()
    {
        if (isDashing) return;

        // Банальное передвижение через физику
        rb.linearVelocity = moveInput * speed;

        // ПОВОРОТ ЗА МЫШКОЙ УДАЛЕН. 
        // Игрок всегда смотрит прямо (или вправо, в зависимости от вашего спрайта).
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    private void Dash()
    {
        if (dashCooldown <= 0)
        {
            dashCooldown = dashStartTime;
            StartCoroutine(DashCoroutine());
        }
    }

    private IEnumerator DashCoroutine()
    {
        isDashing = true;
        rb.linearVelocity = moveInput.normalized * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
        rb.linearVelocity = Vector2.zero;
    }

    IEnumerator AnimationCorutine()
    {
        if (animator != null)
        {
            animator.SetFloat("Magic", 1);
            yield return new WaitForSeconds(0.7f);
            animator.SetFloat("Magic", 0);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void Death()
    {
        if (animator != null)
            animator.SetFloat("Death", 2);

        rb.simulated = false;

        StartCoroutine(restoreAfterDeath());
    }

    private IEnumerator restoreAfterDeath()
    {
        yield return new WaitForSeconds(3.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}