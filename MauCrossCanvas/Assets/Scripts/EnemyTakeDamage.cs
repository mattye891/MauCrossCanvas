using System.Collections;
//using System.Diagnostics;
using UnityEngine;


public class EnemyTakeDamage : MonoBehaviour
{
    public float maxHealth = 20;
    public float health;
    public GameManager GM; // drag the GameManager object into the Inspector for this
    public bool isInvincible = false;
    public float iFrameTime;
    private float iDeltaTime;
    public SpriteRenderer SP;
    
    void Start()
    {
        GM = GameObject.FindGameObjectWithTag("Manager").GetComponent<GameManager>();
        SP = GetComponent<SpriteRenderer>();
        //GM.pHealth = maxHealth;
        iDeltaTime = iFrameTime / 10;
    }

    public void TakeDamage(float amount)
    {
        //if (isInvincible) return;

        
        health -= amount;
        //GM.SetHealth(GM.pHealth);
        Debug.Log(health);

        if (health <= 0)
        {
            GameOver();
        }


        //StartCoroutine(InvincibilityFrames());

       
        
        
        //Debug.Log("Player health: " + health);

        
    }

    /*IEnumerator InvincibilityFrames()
    {
        //do the flashing hit effect thing
        Color currentColor = SP.color;
        isInvincible = true;
        for (float t = 0; t < iFrameTime; t += iDeltaTime)
        {
            
            if (currentColor.a == 1)
            {
                currentColor.a = .5f;
                SP.color = currentColor;
            }
            else
            {
                currentColor.a = 1;
                SP.color = currentColor;
            }
            yield return new WaitForSeconds(iDeltaTime);
        }
        
        isInvincible = false;
        currentColor.a = 1;
        SP.color = currentColor;
    }*/
    void GameOver()
    {
        Destroy(this.gameObject);
    }
}