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
    float score = 100;
    public PreciseSoundManager preciseSoundManager;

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
        if (score < 0)
        {
            score = 0; 
        }

        if (CorrectOrIncorrect == "Correct")

        {
            preciseSoundManager.PlaySound("glow_sound");
            score = score + ((storyDifficulty*100) * (1 - (timer / totalStoryDuray)));
            scoreDisplayText.text = "Bonne réponse ! Score : " + score.ToString();
            storyManager.ChangeStory();
            ResetTimer();
        }
        else
        {
            if (storyDifficulty == 1)
                score = score - 50 ; //la moitié du gain total possible

            if (storyDifficulty == 2)
                score = score - 100; 

            if (storyDifficulty == 3)
                score = score - 150;
                    

            scoreDisplayText.text = "Mauvais réponse ! Score : " + score.ToString();
            storyManager.ChangeStory();
            ResetTimer();
        }







    }
}

