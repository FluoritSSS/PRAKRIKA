using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class QuizManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI progressText;
    public Button[] answerButtons;

    private List<Question> questions;
    private int currentQuestionIndex = 0;
    private int score = 0;

    void Start()
    {
        GenerateQuestions();
        questions = questions.OrderBy(q => Random.value).ToList();
        ShowQuestion();
    }


    void GenerateQuestions()
    {
        questions = new List<Question>()
        {
            new Question("Какой из этих статусов являются уникальным?a)bleed,b)sinking deluge,c)tremor,d)poise",
                new string[]{ "Bleed", "Sinking deluge", "Tremor", "Poise"},1),

            new Question("Сколько всего уникальных видов Tremor?a)4,b)5,c)7,d)3",
                new string[]{"4","5","7","3"},2),

            new Question("Какая из этих идентичностей не может быть оглушена a)Molar Office Отис,b)Lobotomy EGO: Sunhower Хитклифф,c)The Index Nursefather И Сан,d)The Pinky Apprentice Синклер",
                new string[]{ "Molar Office Отис", "Lobotomy EGO: Sunhower Хитклифф ", "The Index Nursefather И Сан", "The Pinky Apprentice Синклер" },2),

            new Question("Идентичности с негативной монетой a)The prince of La Manchaland Мерсаулт,b)The Pinky Apprentice Синклер,c)Lobotomy EGO:Knight of Despair Родион,d)Lobotomy EGO:Magic Bullet Отис",
                new string[]{"The prince of La Manchaland Мерсаулт ", "The Pinky Apprentice Синклер", "Lobotomy EGO:Magic Bullet Отис","Lobotomy EGO:Knight of Despair Родион"},3),

            new Question("Кто из них является танком a)Liu Section 6 Измаил,c)Западная секция Zwei Измаил,b)Shi Association Измаил,d)Jeong Office Измаил",
                new string[]{"Liu Section 6 Измаил ","Shi Assocation Измаил","Западная секция Zwei Измаил ","Jeong Office Измаил "},2),

            new Question("Скилл чья сила монеты большe a)Firioso-Replica,b)Arcana Slave,c)Hold On,d)Slash",
                new string[]{"Furioso-Replica","Arcana Slave","Hold on","Slash"},0),

            new Question("Какой из этих скиллов являеся одномонетным a)Ink over,b)Flashing strike,c)Memorial Procession,d)Magic Bullet Fire",
                new string[]{"Ink over","Flashing strike","Memorial Procession","Magic Bullet Fire"},3),

            new Question("Кто обладает особым эффектом Bloodfeast a)Heishou Wu Branch И Сан,b)The Princess of La Manchaland Родион,c)N Corp Fell Bullet И сан,d)The Captain of Peqioud Измаил",
                new string[]{"Heishou Wu Branch И Сан","The Princess of La Manchaland Родион","N Corp Fell Bullet И сан","The Captain of Peqioud Измаил"},1),

            new Question("Какой босс имеет навык, который можт клешнуть определенный персонж a)Дон Кихот Ла Манчалэнд,b)Ким в бамбуковой шляпе,c)Риен,d)Цзя Му",
                new string[]{"Дон Кихот Ла Манчалэнда","Ким в бамбуковой шляпе","Риен","Цзя Му"},2),

            new Question("С каким боссом персонажи сржаются без поддержки a)Калисто&Албина,b)Маттиас&Кира,c)Шиоми Йору,d)Дульсинеа ",
                new string[]{ "Калисто&Албина", "Маттиас&Кира", "Шиоми Йору","Дульсинеа"},2)
        };
    }

    void ShowQuestion()
    {
        Question q = questions[currentQuestionIndex];
        questionText.text = q.questionText;
        progressText.text = (currentQuestionIndex + 1) + " / " + questions.Count;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = q.answers[i];
        }
    }

    public void OnAnswerClicked(int index)
    {
        if (index == questions[currentQuestionIndex].correctAnswerIndex)
        {
            score++;
        }

        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Count)
        {
            ShowQuestion();
        }
        else
        {
            PlayerPrefs.SetInt("LastScore", score);

            int best = PlayerPrefs.GetInt("BestScore", 0);
            if (score > best)
            {
                PlayerPrefs.SetInt("BestScore", score);
            }

            SceneManager.LoadScene("ResultScene");
        }
    }
}