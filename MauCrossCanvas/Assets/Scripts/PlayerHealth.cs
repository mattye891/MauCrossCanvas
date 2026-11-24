using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int health;
    public GameManager gameManager; // drag the GameManager object into the Inspector for this

    void Start()
    {
        health = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log("Player health: " + health);

        if (health <= 0)
        {
            gameManager.GameOver();
        }
    }
}