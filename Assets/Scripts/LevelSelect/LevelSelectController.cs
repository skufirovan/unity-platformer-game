using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelSelectController : MonoBehaviour
{
    [SerializeField] private LevelConfig[] levels;

    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private Transform buttonsParent;
    [SerializeField] private Sprite[] numberSprites;

    private void Start()
    {
        foreach (LevelConfig level in levels)
        {
            GameObject buttonObj =
                Instantiate(buttonPrefab, buttonsParent);

            LevelButtonView view =
                buttonObj.GetComponent<LevelButtonView>();

            view.numberImage.sprite =
                numberSprites[level.levelNumber - 1];

            Button button =
                buttonObj.GetComponent<Button>();

            button.onClick.AddListener(() =>
            {
                SceneManager.LoadScene(level.sceneName);
            });
        }
    }
}