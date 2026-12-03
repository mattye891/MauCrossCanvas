using System.Diagnostics;
using UnityEngine;

public class TakeDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    public float damage = 5f;
    public string compareEnemy = "Enemy";

    [Header("Target Reference")]
    public EnemyTakeDamage enemyTakeDamage;

    // Use OnTriggerEnter2D for 2D games (most common with SpriteRenderer)
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemyTakeDamage = other.GetComponent<EnemyTakeDamage>();

            if (enemyTakeDamage != null)
            {
                enemyTakeDamage.TakeDamage(damage);
            }
        }
    }
}