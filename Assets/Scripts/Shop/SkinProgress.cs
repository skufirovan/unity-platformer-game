using UnityEngine;

public static class SkinProgress
{
    private const string SelectedSkinKey = "SelectedSkin";

    public static string GetSelectedSkinId()
    {
        return PlayerPrefs.GetString(SelectedSkinKey, "default");
    }

    public static void SetSelectedSkin(string skinId)
    {
        PlayerPrefs.SetString(SelectedSkinKey, skinId);
        PlayerPrefs.Save();
    }

    public static bool IsUnlocked(string skinId)
    {
        return PlayerPrefs.GetInt($"Skin_{skinId}_Unlocked", 0) == 1
               || skinId == "default";
    }

    public static void UnlockSkin(string skinId)
    {
        PlayerPrefs.SetInt($"Skin_{skinId}_Unlocked", 1);
        PlayerPrefs.Save();
    }
}