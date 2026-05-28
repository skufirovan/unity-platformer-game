using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLevelEvents : MonoBehaviour
{
    [SerializeField] private GameObject finishPanel;
    [SerializeField] private AudioClip deathSound;

    private bool isFinished;
    private bool isDead;

    private void Start()
    {
        if (finishPanel != null)
            finishPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead || isFinished)
            return;

        if (other.CompareTag("Respawn"))
        {
            Die();
            return;
        }

        if (other.CompareTag("Finish"))
        {
            FinishLevel();
        }
    }

    private void Die()
    {
        isDead = true;

        Time.timeScale = 1f;
        GamePauseState.IsPaused = false;

        StartCoroutine(RestartAfterDeath());
    }

    private void FinishLevel()
    {
        isFinished = true;

        GamePauseState.IsPaused = true;
        Time.timeScale = 0f;

        if (finishPanel != null)
            finishPanel.SetActive(true);

        Cursor.visible = true;
    }

    private IEnumerator RestartAfterDeath()
    {
        AudioManager.Instance?.PlaySfx(deathSound);

        yield return new WaitForSeconds(0.3f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}