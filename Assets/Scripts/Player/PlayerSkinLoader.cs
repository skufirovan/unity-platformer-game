using UnityEngine;

public class PlayerSkinLoader : MonoBehaviour
{
    [SerializeField] private SkinDatabase skinDatabase;
    [SerializeField] private Animator animator;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        ApplySelectedSkin();
    }

    private void ApplySelectedSkin()
    {
        string selectedSkinId = SkinProgress.GetSelectedSkinId();
        SkinConfig skin = skinDatabase.GetSkinById(selectedSkinId);

        if (skin == null || skin.animatorOverride == null)
            return;

        animator.runtimeAnimatorController = skin.animatorOverride;
    }
}