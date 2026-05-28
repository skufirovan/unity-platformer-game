using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject settingsPanel;

    public Toggle fullscreenToggle;
    public Slider musicVolumeSlider;

    void Start()
    {
        SetupFullscreenToggle();
        SetupMusicVolume();
    }

    void SetupFullscreenToggle()
    {
        if (fullscreenToggle == null) return;

        bool savedFullscreen = 
            PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        
        Screen.fullScreen = savedFullscreen;
        fullscreenToggle.isOn = savedFullscreen;

        fullscreenToggle.onValueChanged.RemoveAllListeners();
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }

    void SetupMusicVolume()
    {
        if (musicVolumeSlider == null) return;

        float saved = PlayerPrefs.GetFloat("MusicVolume", 0.3f);
        musicVolumeSlider.value = saved;

        musicVolumeSlider.onValueChanged.RemoveAllListeners();
        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);

        SetMusicVolume(saved);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", value);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVolume(value);
        }
        else
        {
            Debug.LogWarning("AudioManager.Instance не найден. Проверь, есть ли AudioManager в сцене Menu.");
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Выход из игры");
    }
}