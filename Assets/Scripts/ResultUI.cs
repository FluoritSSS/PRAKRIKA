using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultUI : MonoBehaviour
{
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI bestText;

    void Start()
    {
        int score = PlayerPrefs.GetInt("LastScore", 0);
        int best = PlayerPrefs.GetInt("BestScore", 0);

        resultText.text = "Ваш результат: " + score + " из 10";
        bestText.text = "Лучший результат: " + best;
    }

    public void Restart()
    {
        SceneManager.LoadScene("QuizScene");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
