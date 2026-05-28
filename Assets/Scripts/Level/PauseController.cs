using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pauseRoot;

    private bool isPaused;
    private InputAction pauseAction;

    private void Awake()
    {
        pauseAction = new InputAction(
            "Pause",
            InputActionType.Button,
            "<Keyboard>/escape"
        );
    }

    private void OnEnable()
    {
        pauseAction.Enable();
    }

    private void OnDisable()
    {
        pauseAction.Disable();
    }

    private void Start()
    {
        SetPauseState(false);
    }

    private void Update()
    {
        if (pauseAction.WasPressedThisFrame())
            TogglePause();
    }

    public void TogglePause()
    {
        SetPauseState(!isPaused);
    }

    public void Pause()
    {
        SetPauseState(true);
    }

    public void Resume()
    {
        SetPauseState(false);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        GamePauseState.IsPaused = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        GamePauseState.IsPaused = false;

        SceneManager.LoadScene("Menu");
    }

    private void SetPauseState(bool value)
    {
        isPaused = value;
        GamePauseState.IsPaused = value;

        Time.timeScale = value ? 0f : 1f;

        if (pauseRoot != null)
            pauseRoot.SetActive(value);

        Cursor.visible = value;
    }
}