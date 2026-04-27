using UnityEngine;
using UnityEngine.InputSystem;

public class AdvancedPlayerController : MonoBehaviour
{
    Rigidbody2D rb;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sprintSpeed = 9f;

    [Header("Jump")]
    [SerializeField] float jumpForce = 12f;
    [SerializeField] int maxJumps = 2;
    int jumpsLeft;

    [Header("Dash")]
    [SerializeField] float dashSpeed = 20f;
    [SerializeField] float dashDuration = 0.15f;
    bool isDashing;
    float dashTimer;
    float dashDirection;

    [Header("Crouch")]
    [SerializeField] float crouchSpeedMultiplier = 0.5f;
    bool isCrouching;

    [Header("Ground Check")]
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.1f;
    [SerializeField] LayerMask groundLayer;
    bool isGrounded;

    // Input values read from callbacks
    Vector2 moveInput;
    bool sprintHeld;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // ---- Input System callbacks (wire these up in Player Input component) ----

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnSprint(InputValue value)
    {
        sprintHeld = value.isPressed;
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && jumpsLeft > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsLeft--;
        }
    }

    public void OnDash(InputValue value)
    {
        if (value.isPressed && !isDashing)
        {
            isDashing = true;
            dashTimer = dashDuration;
            dashDirection = moveInput.x != 0 ? Mathf.Sign(moveInput.x) : 1f;
        }
    }

    public void OnCrouch(InputValue value)
    {
        isCrouching = value.isPressed;
    }

    // ---- Unity loop ----

    void Update()
    {
        CheckGrounded();
        HandleDashTimer();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded) jumpsLeft = maxJumps;
    }

    void HandleMovement()
    {
        if (isDashing)
        {
            rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0);
            return;
        }

        float speed = sprintHeld ? sprintSpeed : moveSpeed;
        if (isCrouching) speed *= crouchSpeedMultiplier;

        rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);
    }

    void HandleDashTimer()
    {
        if (!isDashing) return;
        dashTimer -= Time.deltaTime;
        if (dashTimer <= 0) isDashing = false;
    }

    void OnDrawGizmos()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}