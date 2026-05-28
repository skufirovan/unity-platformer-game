using UnityEngine;

[CreateAssetMenu(menuName = "Game/Skin Database")]
public class SkinDatabase : ScriptableObject
{
    public SkinConfig[] skins;

    public SkinConfig GetSkinById(string id)
    {
        foreach (SkinConfig skin in skins)
        {
            if (skin.skinId == id)
                return skin;
        }

        return skins.Length > 0 ? skins[0] : null;
    }
}