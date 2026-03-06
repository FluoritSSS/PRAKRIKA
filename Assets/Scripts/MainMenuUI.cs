using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    public TextMeshProUGUI bestScoreText;

    void Start()
    {
        int best = PlayerPrefs.GetInt("BestScore", 0);
        bestScoreText.text = "Лучший результат: " + best + " из 10";
    }

    public void StartQuiz()
    {
        SceneManager.LoadScene("QuizScene");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}