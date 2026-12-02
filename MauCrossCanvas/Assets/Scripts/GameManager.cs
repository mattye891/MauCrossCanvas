using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    public Slider healthBar;
    public float pHealth = 20;

    private void Start()
    {
        SetHealth(pHealth);
    }

    public void SetHealth(float health)
    {
        healthBar.value = health;
    }

    // Called by PlayerHealth when health reaches zero
    public void GameOver()
    {
        Debug.Log("Game Over");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}