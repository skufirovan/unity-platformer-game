using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [SerializeField] private float jumpForce = 12f;

    private Animator animator;

    private static readonly int Activate =
        Animator.StringToHash("Activate");

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (!other.TryGetComponent<Rigidbody2D>(
                out Rigidbody2D rb))
            return;

        rb.linearVelocity =
            new Vector2(rb.linearVelocity.x, 0f);

        rb.AddForce(
            Vector2.up * jumpForce,
            ForceMode2D.Impulse
        );

        animator.SetTrigger(Activate);
    }
}