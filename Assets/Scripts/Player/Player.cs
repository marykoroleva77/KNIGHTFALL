using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [Header("Настройки удара")]
    public float attackRange = 1.5f;      // Радиус удара
    public double attackDamage = 0.5;     // Урон (у манекена 10 HP)
    public float attackCooldown = 0.5f;   // Перезарядка (в секундах)
    public LayerMask enemyLayers;         // Слой врагов

    [Header("Ссылки")]
    public Transform attackPoint;         // Точка, откуда наносится удар

    private float nextAttackTime = 0f;

    void Update()
    {
        // Атака по нажатию клавиши F (можно поменять на E или ЛКМ)
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        // Проигрываем визуальный эффект (вспышку) на точке удара
        StartCoroutine(FlashAttackPoint());

        // Ищем всех врагов в радиусе удара
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            // Пытаемся найти на враге скрипт Enemy (или его наследника, как TrainingDummy)
            Enemy enemy = enemyCollider.GetComponent<Enemy>();

            if (enemy != null)
            {
                // Наносим урон
                enemy.TakeMeleeDamage(attackDamage);
                Debug.Log($"Попадание по {enemy.name}! Нанесено урона: {attackDamage}");
            }
        }
    }

    // Простая визуализация удара (чтобы было видно, что мы бьем)
    private IEnumerator FlashAttackPoint()
    {
        SpriteRenderer sr = attackPoint.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.enabled = true;
            yield return new WaitForSeconds(0.1f);
            sr.enabled = false;
        }
    }

    // Рисуем радиус удара в редакторе Unity (Gizmos)
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}