using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerController playerController;

    private static readonly int IsGrounded =
        Animator.StringToHash("IsGrounded");

    private static readonly int VerticalSpeed =
        Animator.StringToHash("VerticalSpeed");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (playerController == null)
            playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (animator == null || playerController == null)
            return;

        animator.SetBool(IsGrounded, playerController.IsGrounded);
        animator.SetFloat(VerticalSpeed, playerController.VerticalSpeed);
    }
}