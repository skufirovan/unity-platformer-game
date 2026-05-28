using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Config")]
public class LevelConfig : ScriptableObject
{
    public int levelNumber;
    public string levelName;
    public string sceneName;
    public AudioClip musicClip;
}
