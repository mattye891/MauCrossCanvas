using System.Collections;
using UnityEngine;

public class BarkBarkWoofWoof : MonoBehaviour
{
    public bool goLeft = true;
    public float moveSpeed = 2.0f;
    public int direction = 1;
    public Vector2 startingScale;

    [Header("Charge")]
    public float chargeRange = 5f;
    public float chargeSpeed = 7f;
    public float chargeDuration = 5.0f;   // max charge time (safety cap)
    public float overshootTime = 1.5f;    // how long to keep running after passing the player
    public float chargeCooldown = 2.0f;

    private Transform player;
    private bool isCharging = false;
    private float chargeEndTime = 0f;
    private float nextChargeTime = 0f;
    private float overshootEndTime = -1f;
    bool playerInFront;
    public float whatISay;

    void Start()
    {
        startingScale = transform.localScale;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        playerInFront = (player.position.x - transform.position.x) * direction > 0;
        // Set facing direction
        if (goLeft)
        {
            direction = -1;
            transform.localScale = startingScale;
        }
        else
        {
            direction = 1;
            transform.localScale = new Vector2(-startingScale.x, startingScale.y);
        }

        TryStartCharge();

        if (isCharging)
        {
            // Has the wolf run past the player?
            bool playerBehind = (player.position.x - transform.position.x) * direction < 0;

            if (playerBehind && overshootEndTime < 0f)
                overshootEndTime = Time.time + overshootTime;

            // Turn around after overshooting, or when the safety cap runs out
            if ((overshootEndTime >= 0f && Time.time >= overshootEndTime) || Time.time >= chargeEndTime)
                StopCharge(true);
        }
        //Check if the wolf is still charging but the player has jumped over, this check works
        else if (isCharging && !playerInFront)
        {
            StartCoroutine(WoofWait());

        }

        float speed = isCharging ? chargeSpeed : moveSpeed;
        transform.Translate(new Vector2(direction, 0) * speed * Time.deltaTime);
    }

    void TryStartCharge()
    {
        if (isCharging || player == null || Time.time < nextChargeTime) return;

        float distance = Vector2.Distance(transform.position, player.position);
        

        if (distance <= chargeRange && playerInFront)
        {
            isCharging = true;
            overshootEndTime = -1f;
            chargeEndTime = Time.time + chargeDuration;
            
        }
    }

    void StopCharge(bool turnToPlayer)
    {
        
        isCharging = false;
        overshootEndTime = -1f;
        nextChargeTime = Time.time + chargeCooldown;

        if (turnToPlayer && player != null)
            goLeft = player.position.x < transform.position.x;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyCollider") || other.CompareTag("Enemy"))
        {
            Debug.Log("Trigger");
            goLeft = !goLeft;
            if (isCharging) StopCharge(false);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("EnemyCollider") || other.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Collision");
            goLeft = !goLeft;
            if (isCharging) StopCharge(false);
        }
    }
    //have the wolf keep charging for a set amount of time before turning around, currently doesn't work properly
    IEnumerator WoofWait()
    {
        Debug.Log("Coroutune");
        yield return new WaitForSeconds(whatISay);
        goLeft = !goLeft;
        StopCharge(true);
        
    }
}