using UnityEngine;

[CreateAssetMenu(menuName = "Game/Skin Config")]
public class SkinConfig : ScriptableObject
{
    public string skinId;
    public string skinName;
    public int skinPrice;
    public Sprite preview;
    public AnimatorOverrideController animatorOverride;
    public bool unlockedByDefault;
}