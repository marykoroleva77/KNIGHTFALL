using UnityEngine;

public class TrainingDummy : Enemy
{
    [SerializeField] private float maxHealth = 10f;

    protected override void Start()
    {
        // Не вызываем base.Start(), чтобы манекен не искал игрока и не пытался бежать
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        animator = GetComponent<Animator>(); // чтобы не было ошибок, если он есть
    }

    protected override void Update()
    {
        // Пустой Update. Манекен стоит на месте и не двигается.
    }

    public override void Death()
    {
        // Вместо смерти манекен просто восстанавливает здоровье
        health = maxHealth;
        Debug.Log($"Манекен уничтожен! Здоровье восстановлено до {maxHealth}");

        // Эффект вспышки (если есть SpriteRenderer)
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            StartCoroutine(FlashEffect(sr));
        }
    }

    private System.Collections.IEnumerator FlashEffect(SpriteRenderer sr)
    {
        Color originalColor = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        sr.color = originalColor;
    }
}