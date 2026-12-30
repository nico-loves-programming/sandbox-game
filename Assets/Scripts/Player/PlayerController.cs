using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference downAction;

    [Header("References")]
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private Animator animator;

    [Header("Movement")]
    [SerializeField] private float maxRunSpeed = 8f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 70f;
    [SerializeField, Range(0f, 1f)] private float airControl = 0.8f;

    [Header("Jump")]
    [SerializeField] private float jumpVelocity = 14f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float fallGravityMultiplier = 1.6f;
    [SerializeField] private float maxFallSpeed = 25f;
    [SerializeField] private float jumpBufferTime = 0.1f;
    [SerializeField] private float coyoteTime = 0.08f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private float groundCheckDistance = 0.05f;

    [Header("One-Way Platforms")]
    [SerializeField] private float dropThroughTime = 0.3f;

    private Rigidbody2D rb;
    private Collider2D col;

    private float moveInput;
    private float defaultGravityScale;
    private float jumpBufferCounter;
    private float coyoteCounter;

    private bool isGrounded;
    private bool isJumping;

    private OneWayPlatform currentPlatform;

    private bool IsInventoryOpen => inventoryController != null && inventoryController.IsInventoryOpen;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        defaultGravityScale = rb.gravityScale;
        rb.freezeRotation = true;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
        downAction.action.Enable();

        jumpAction.action.performed += OnJumpPerformed;
        jumpAction.action.canceled += OnJumpCanceled;
        downAction.action.performed += OnDownPerformed;
    }

    private void OnDisable()
    {
        jumpAction.action.performed -= OnJumpPerformed;
        jumpAction.action.canceled -= OnJumpCanceled;
        downAction.action.performed -= OnDownPerformed;
    }

    private void Update()
    {
        if (IsInventoryOpen)
        {
            moveInput = 0f;
            jumpBufferCounter = 0f;
            UpdateWalkingAnimation();
            return;
        }

        moveInput = moveAction.action.ReadValue<Vector2>().x;

        HandleFlip();

        jumpBufferCounter -= Time.deltaTime;
        coyoteCounter -= Time.deltaTime;

        UpdateWalkingAnimation();
    }

    private void FixedUpdate()
    {
        CheckGround();

        if (IsInventoryOpen)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            HandleGravity();
            return;
        }

        HandleHorizontalMovement();
        HandleJump();
        HandleGravity();
    }

    private void UpdateWalkingAnimation()
    {
        if (animator == null) return;

        bool isWalking = isGrounded && Mathf.Abs(moveInput) > 0.01f;
        animator.SetBool("isWalking", isWalking);
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        if (IsInventoryOpen) return;

        jumpBufferCounter = jumpBufferTime;
    }

    private void OnJumpCanceled(InputAction.CallbackContext ctx)
    {
        if (IsInventoryOpen) return;

        if (isJumping && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }

        isJumping = false;
    }

    private void OnDownPerformed(InputAction.CallbackContext ctx)
    {
        if (IsInventoryOpen) return;

        if (isGrounded && currentPlatform != null)
        {
            StartCoroutine(DropThrough(currentPlatform));
        }
    }

    private void HandleFlip()
    {
        if (Mathf.Abs(moveInput) < 0.01f) return;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(moveInput);
        transform.localScale = scale;
    }

    private void HandleHorizontalMovement()
    {
        float targetSpeed = moveInput * maxRunSpeed;
        float rate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;

        if (!isGrounded) rate *= airControl;

        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
    }

    private void HandleJump()
    {
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpVelocity);

            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            isJumping = true;
        }
    }

    private void HandleGravity()
    {
        bool falling = rb.linearVelocity.y < 0f;

        rb.gravityScale = falling ? defaultGravityScale * fallGravityMultiplier : defaultGravityScale;

        if (rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed);
        }
    }

    private void CheckGround()
    {
        Bounds b = col.bounds;
        Vector2 size = new Vector2(b.size.x * 0.9f, b.size.y);

        RaycastHit2D hit = Physics2D.BoxCast(b.center, size, 0f, Vector2.down, groundCheckDistance, groundLayers);

        bool wasGrounded = isGrounded;
        isGrounded = hit.collider != null && rb.linearVelocity.y <= 0.01f;

        currentPlatform = isGrounded ? hit.collider.GetComponent<OneWayPlatform>() : null;

        if (isGrounded)
        {
            coyoteCounter = coyoteTime;

            if (!wasGrounded) isJumping = false;
        }
    }

    private IEnumerator DropThrough(OneWayPlatform platform)
    {
        Collider2D platformCol = platform.Collider;

        Physics2D.IgnoreCollision(col, platformCol, true);

        yield return new WaitForSeconds(dropThroughTime);

        Physics2D.IgnoreCollision(col, platformCol, false);
    }
}
