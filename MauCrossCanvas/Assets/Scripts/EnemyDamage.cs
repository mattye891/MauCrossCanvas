using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    // Set this to a different number on each enemy type in the Inspector
    public int damage = 10;
   
    private void OnCollisionEnter2D(Collision2D other)
    {
        

        if (other.gameObject.CompareTag("Player"))
        {
            
            other.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage);
            
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

            other.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage);

        }
    }


}