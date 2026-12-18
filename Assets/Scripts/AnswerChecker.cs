using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnswerChecker : MonoBehaviour
{
    // Start is called before the first frame update
    public  StoryManager storyManager;
    public PreciseSoundManager preciseSoundManager;

    // Update is called once per frame
    void Update()
    {

    }

    public void CheckAnswer(string CorrectOrIncorrect)
    {
        if (CorrectOrIncorrect == "Correct")
           
        {
            preciseSoundManager.PlaySound("glow_sound");
            storyManager.ChangeStory();
        }
        else
        {
            storyManager.ChangeStory();
        }
    }
}

