using UnityEngine;

public class BreathAttack : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnParticleCollision(GameObject other)
    {
        if (gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Enemy Collision Check");
        }
    }
}
