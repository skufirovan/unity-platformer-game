using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Jump")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float groundCheckExtra = 0.15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private AudioClip jumpSound;

    public bool IsGrounded { get; private set; }
    public float VerticalSpeed => rb.linearVelocity.y;

    private Rigidbody2D rb;
    private Collider2D col;

    [SerializeField] private float jumpBufferTime = 0.12f;
    private float jumpBufferTimer;
    private InputAction jumpAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Mouse>/leftButton");
        jumpAction.AddBinding("<Touchscreen>/primaryTouch/press");
    }

    private void OnEnable()
    {
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        jumpAction.Disable();
    }

    private void Update()
    {
        if (GamePauseState.IsPaused)
            return;

        if (jumpAction.WasPressedThisFrame())
            jumpBufferTimer = jumpBufferTime;

        if (jumpBufferTimer > 0f)
            jumpBufferTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        CheckGround();
        HandleJump();
    }

    private void HandleJump()
    {
        if (jumpBufferTimer <= 0f)
            return;
        
        if (!IsGrounded)
            return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        
        AudioManager.Instance.PlaySfx(jumpSound);

        jumpBufferTimer = 0f;
    }

    private void CheckGround()
    {
        Vector2 origin = col.bounds.center;
        float rayLength = col.bounds.extents.y + groundCheckExtra;

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            Vector2.down,
            rayLength,
            groundLayer
        );

        IsGrounded = hit.collider != null;
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D c = GetComponent<Collider2D>();

        if (c == null)
            return;

        Vector2 origin = c.bounds.center;
        float rayLength = c.bounds.extents.y + groundCheckExtra;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin, origin + Vector2.down * rayLength);
    }
}