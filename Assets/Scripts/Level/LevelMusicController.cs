using UnityEngine;

public class LevelMusicController : MonoBehaviour
{
    [SerializeField] private LevelConfig config;

    private void Start()
    {
        AudioManager.Instance.PlayMusic(config.musicClip);
    }
}