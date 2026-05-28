using UnityEngine;

public class ShopController : MonoBehaviour
{
    [SerializeField] private SkinDatabase skinDatabase;

    [SerializeField] private GameObject skinButtonPrefab;
    [SerializeField] private Transform buttonsParent;

    private void Start()
    {
        CreateSkinButtons();
    }

    private void CreateSkinButtons()
    {
        foreach (SkinConfig skin in skinDatabase.skins)
        {
            GameObject obj =
                Instantiate(skinButtonPrefab, buttonsParent);

            SkinButtonView view =
                obj.GetComponent<SkinButtonView>();

            SetupButton(view, skin);
        }
    }

    private void SetupButton(
        SkinButtonView view,
        SkinConfig skin
    )
    {
        view.previewImage.sprite = skin.preview;

        bool isUnlocked =
            SkinProgress.IsUnlocked(skin.skinId);

        bool isSelected =
            SkinProgress.GetSelectedSkinId() ==
            skin.skinId;

        view.button.interactable = true;

        view.button.onClick.RemoveAllListeners();

        // НЕ КУПЛЕН
        if (!isUnlocked)
        {
            view.actionText.text =
                skin.skinPrice.ToString();

            view.button.onClick.AddListener(() =>
            {
                BuySkin(skin);
            });

            return;
        }

        // ВЫБРАН
        if (isSelected)
        {
            view.actionText.text = "Выбрано";

            view.button.interactable = false;

            return;
        }

        // КУПЛЕН НО НЕ ВЫБРАН
        view.actionText.text = "Выбрать";

        view.button.onClick.AddListener(() =>
        {
            SelectSkin(skin);
        });
    }

    private void BuySkin(SkinConfig skin)
    {
        // ПОКА БЕЗ ВАЛЮТЫ
        SkinProgress.UnlockSkin(skin.skinId);

        RefreshShop();
    }

    private void SelectSkin(SkinConfig skin)
    {
        SkinProgress.SetSelectedSkin(skin.skinId);

        RefreshShop();
    }

    private void RefreshShop()
    {
        foreach (Transform child in buttonsParent)
        {
            Destroy(child.gameObject);
        }

        CreateSkinButtons();
    }
}