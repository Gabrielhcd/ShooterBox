using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] TMP_Text enemiesLeftTxt;
    [SerializeField] GameObject youWinTxt;
    int enemiesLeft = 0;
    const string ENEMIES_LEFT_STRING = "Enemies Left: ";

    public void UpdateEnemiesLeft(int amount)
    {
        enemiesLeft += amount;
        enemiesLeftTxt.text = ENEMIES_LEFT_STRING + enemiesLeft.ToString();
        if (enemiesLeft <= 0)
        {
            youWinTxt.SetActive(true);
        }
    }

    public void RestartLevelBtn()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }

    public void QuitBtn()
    {
        Debug.LogWarning("Quit");
        Application.Quit();
    }
}
