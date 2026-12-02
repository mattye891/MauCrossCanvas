using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.DebugUI;

public class PlayerControl : MonoBehaviour
{
    [Header("Components")]
    Rigidbody2D rb;
    public Collider2D playerCollider;
    Animator animator;
    public GameObject breathLeft;
    public GameObject breathRight;
    public GameObject breathObj;

    [Header ("Movement Variables")]
    public float moveSpeed = 10.0f;
    public int facingDirection = 1;
    public Vector2 directionP;
    public Vector2 startingScale;
    public Vector2 breathStartScale;

    [Header("Jump Stuff")]
    public int jumpCount = 0;
    public float jumpForce = 50.0f;
    public float jumpCutMultiplier = .5f;
    public float normalGravity;
    public float fallGravity;
    public float jumpGravity;
   
    [Header("Bools")]
    public bool isTouchingWall;
    public bool isClimbing;
    public bool isWallJumping;
    public bool canDash = true;
    bool isDashing;
    public bool canDoubleJump;
    public bool isGrounded = false;
    public bool canResetCling;
    public bool canMove = true;

    [Header("Climb Settings")]
    public float wallJumpForceX = 11f;
    public float wallJumpForceY = 40f;   // set this close to your jumpForce
    public float wallJumpDuration = 0.18f;
    public Transform wallCheck;
    public float wallRad;
    public float clingTime;
    public float remainingTime;
    public float wallSlideSpeed = 2f;    // fall speed while on a wall

    [Header("Input Actions")]
    public InputActionReference playerMove;
    public InputActionReference playerJump;
    public InputActionReference playerDash;
    public InputActionReference playerLight;
    public InputActionReference playerHeavy;
    public InputActionReference playerBreath;

    [Header("Ground Check")]
    
    public Transform groundCheck;
    public float groundCheckRad;
    public LayerMask groundLayer;
    [Header("Dash Stuff")]
    public LayerMask enemyLayer;
    [SerializeField]
    private TrailRenderer tr;
    public float dashPower;
    public float dashTime;


    void Start()
    {
        //canMove = true;
        //set rigid body
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = normalGravity;
        startingScale = transform.localScale;
        
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        
        if (!canMove)
        {
            directionP.x = 0;
            return;
        }
        if (isDashing)
        {
            
            return;
        }

        // read input first so everything below uses this frame's value
        directionP = playerMove.action.ReadValue<Vector2>();

        if (directionP.x != 0)
        {
            animator.SetBool("IsRunning", true);
        }
        else
        {
            animator.SetBool("IsRunning", false);
        }

        if (jumpCount < 1)
        {
            canDoubleJump = true;
        }
        else canDoubleJump = false;

        CheckGrounded();
        if (isGrounded)
        {
            canDash = true;
            jumpCount = 0;
        }
        isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, wallRad, groundLayer);

        if (isTouchingWall && !isGrounded) canResetCling = false;
        else canResetCling = true;

        if (canResetCling)
        {
            remainingTime = clingTime;
        }

        if (isTouchingWall && !isGrounded)
        {
            isClimbing = true;
            jumpCount = 0;
        }
        else isClimbing = false;

        if (!isClimbing) Flip();
        ApplyVariableGravity();
    }

    private void FixedUpdate()
    {
        // don't steer for a moment after a wall jump
        if (!isWallJumping)
        {
            float xVel = directionP.x * moveSpeed;

            // pushing into the wall: no sideways force, so friction can't hold you up
            bool holdingTowardWall = Mathf.Abs(directionP.x) > 0.1f && Mathf.Sign(directionP.x) == facingDirection;
            if (isClimbing && holdingTowardWall) xVel = 0f;

            rb.linearVelocity = new Vector2(xVel, rb.linearVelocityY);
        }
        if (isDashing)
        {
            rb.linearVelocity = new Vector2(dashPower * facingDirection, 0f);

        }
        if (remainingTime > 0)
        {
            remainingTime -= Time.fixedDeltaTime;
            wallSlideSpeed = 0;
        }
        else
        {
            wallSlideSpeed = 3.0f;
        }
        // on a wall: always fall slowly, held or not
        if (isClimbing && !isWallJumping && !isDashing && rb.linearVelocityY <= 0f)
        {
            
            rb.linearVelocity = new Vector2(rb.linearVelocityX, -wallSlideSpeed);
        }
    }
    

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRad, groundLayer);
        if (isGrounded)
        {
            animator.SetBool("IsGrounded", true);
            canResetCling = true;
        }
        else
        { 
            animator.SetBool("IsGrounded", false);
            canResetCling = false;
        }
    }

    void Flip()
    {
        if (directionP.x > 0)
        {
            facingDirection = 1;
        }
        else if (directionP.x < 0)
        {
            facingDirection = -1;
        }
        transform.localScale = new Vector2(startingScale.x * facingDirection, startingScale.y);
        
    }

    private void OnEnable()
    {
        playerJump.action.started += PlayerJump;
        playerDash.action.performed += PlayerDash;
        playerLight.action.started += PlayerLight;
        playerHeavy.action.started += PlayerHeavy;
        playerBreath.action.performed += PlayerBreath;

    }

    private void OnDisable()
    {
        playerJump.action.started -= PlayerJump;
        playerDash.action.performed -= PlayerDash;
        playerBreath.action.performed -= PlayerBreath;
        playerLight.action.started -= PlayerLight;
        playerHeavy.action.started -= PlayerHeavy;
    }

    void ApplyVariableGravity()
    {
        if (rb.linearVelocity.y < -.1f)
        {
            rb.gravityScale = fallGravity;
        }
        else if (rb.linearVelocity.y > .1f)
        {
            rb.gravityScale = jumpGravity;
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
    }

    public void PlayerLight(InputAction.CallbackContext context)
    {
        animator.SetTrigger("RegAttack");
    }

    public void PlayerHeavy(InputAction.CallbackContext context)
    {
        animator.SetTrigger("StrongAttack");
    }

    public void PlayerBreath(InputAction.CallbackContext context)
    {
        //figure out breath stuff
        if (context.ReadValueAsButton())
        {
            Debug.Log("Is this triggering ON?");
            breathObj.SetActive(true);
            if (facingDirection > 0) breathRight.SetActive(true);
            else breathLeft.SetActive(true);
            canMove = false;
            animator.SetTrigger("BreathStart");
            animator.SetBool("IsBreathing", true);
            
        }
        else
        {
            Debug.Log("Is this triggering OFF?");
            animator.SetBool("IsBreathing", false);
            breathLeft.SetActive(false);
            breathRight.SetActive(false);
            breathObj.SetActive(false);
        }
        
    }

    public void PlayerJump(InputAction.CallbackContext context)
    {
        
        if (isClimbing && context.ReadValueAsButton())
        {
            StartCoroutine(WallJump());
        }
        else if (isGrounded && context.ReadValueAsButton())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;
            animator.SetBool("IsJumping", true);
            
        }
        else if (canDoubleJump && context.ReadValueAsButton())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;
        }
        else
        {
            if (rb.linearVelocity.y > 0) //still in air
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * jumpCutMultiplier);
                animator.SetBool("IsJumping", false);
            }
        }
    }

    IEnumerator WallJump()
    {
        isWallJumping = true;

        // push away from the wall and up, and face away from the wall right away
        rb.linearVelocity = new Vector2(wallJumpForceX * -facingDirection, wallJumpForceY);
        facingDirection = -facingDirection;
        transform.localScale = new Vector2(startingScale.x * facingDirection, startingScale.y);

        yield return new WaitForSeconds(wallJumpDuration);
        isWallJumping = false;
    }

    private void PlayerDash(InputAction.CallbackContext context)
    {
        if (context.performed && canDash)
        {
            
            StartCoroutine(Dash());
        }
    }

    IEnumerator Dash()
    {
        Debug.Log("Dashing");
        playerCollider.enabled = false;
        animator.SetTrigger("Dash");
        canDash = false;
        isDashing = true;
        float currentGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        tr.emitting = true;
        gameObject.GetComponent<PolygonCollider2D>().excludeLayers = enemyLayer;

        yield return new WaitForSeconds(dashTime);

        rb.gravityScale = currentGravity;
        playerCollider.enabled = true;
        isDashing = false;
        tr.emitting = false;
        gameObject.GetComponent<PolygonCollider2D>().includeLayers = Physics.AllLayers;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRad);
        Gizmos.color = Color.aquamarine;
        Gizmos.DrawWireSphere(wallCheck.position, wallRad);
    }
}