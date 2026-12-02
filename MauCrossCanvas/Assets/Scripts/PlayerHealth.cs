using System.Collections;
using UnityEngine;


public class PlayerHealth : MonoBehaviour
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

    public void TakeDamage(int amount)
    {
        if (isInvincible) return;

        
        GM.pHealth -= amount;
        GM.SetHealth(GM.pHealth);

        if (GM.pHealth <= 0)
        {
            GM.GameOver();
        }


        StartCoroutine(InvincibilityFrames());

       
        
        
        //Debug.Log("Player health: " + health);

        
    }

    IEnumerator InvincibilityFrames()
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
    }
}