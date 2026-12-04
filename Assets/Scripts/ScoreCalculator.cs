using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreCalculator : MonoBehaviour
{
    public TextMeshProUGUI textTimer;
    public TextMeshProUGUI scoreDisplayText;
    int timer;
    public StoryManager storyManager;
    int score = 100;

    // Start is called before the first frame update
    void Start()
    {
        scoreDisplayText.text = score.ToString();
        InvokeRepeating("Timer", 0f, 1f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Timer()
    {
        timer = timer + 1;
        textTimer.text = timer.ToString();//pour convertir en string
    }

    public void ResetTimer()
    {
        timer = 0;


    }

    public void CalculateScore(string CorrectOrIncorrect, int storyDifficulty, int totalStoryDuray)
    {
        if (CorrectOrIncorrect == "Correct")

        {
            score = score + (100 * storyDifficulty) * ((1 - (timer / totalStoryDuray)));
            print(score);
            scoreDisplayText.text = "Bonne réponse ! Score :" + score.ToString();
            storyManager.ChangeStory();
            ResetTimer();
        }
        else
        {
            score = score - ((100 * storyDifficulty) / 2);
            print(score);
            scoreDisplayText.text = "Mauvais réponse ! Score :" + score.ToString();
            storyManager.ChangeStory();
            ResetTimer();
        }







    }
}

