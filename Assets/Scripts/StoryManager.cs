using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class StoryManager : MonoBehaviour
{
    public FontManager fontManager;
    public SpriteChanger spriteChangerComrade;
    public SpriteChanger spriteChangerGoulag;
    public TextAsset storycsv;
    public TextMeshProUGUI textSpeakerUp;
    public TextMeshProUGUI textSpeakerDown;
    public ScoreCalculator scoreCalculator;
    float textSpeedSpeakerUp;
    float textSpeedSpeakerDown;
    string[,] storyGrid;
    int indexSpeakerUp;
    int totalStoryDuray;
    int indexSpeakerDown;
    string trueAnswer;
    float timerBeforeChangingDialog;
    int randomStory;
    int randomStoryIndex;
    int storyDifficulty;
    List<int> storyIndexList = new List<int>();
    ActiveSpeaker activeSpeaker = ActiveSpeaker.ActiveSpeakerUp;
    public PreciseSoundManager preciseSoundManager;
    public RandomSoundManager randomSoundManagerGoulag;
    public RandomSoundManager randomSoundManagerSpeaking;

    // Start is called before the first frame update
    void Start()
    {
        storyGrid = CSVReader.SplitCsvGrid(storycsv.text);
        print(storyGrid.GetLength(0) + " " + storyGrid.GetLength(1));
        textSpeakerUp.text = "";
        textSpeakerDown.text = " ";
        randomSoundManagerSpeaking.RandomSoundWithSetAside(); //on lance le 1er dialogueS

        for (int i = 1; i < storyGrid.GetLength(1); i++)
        {
            if (storyGrid[0, i] != "" && storyGrid[0, i] != null)
            {
                storyIndexList.Add(i);
            }
        }
        foreach (int storyIndex in storyIndexList)
        {
            print("Dans la liste : " + storyIndex);
        }

        ChangeStory();
    }

    // Update is called once per frame
    void Update()
    {


    }

    public IEnumerator TestTextDefile(TextMeshProUGUI textMeshProUGUI, string textToDisplay, float delayDuration)
    {
        
        textMeshProUGUI.text = "";
        foreach (char character in textToDisplay)
        {
            textMeshProUGUI.text += character;
            yield return new WaitForSeconds(delayDuration);
            
        }
        Invoke("ChangeSpeaker", 1.5f);
    }
    public void ChangeSpeaker()
    {

        {
            switch (activeSpeaker)
            {
                case ActiveSpeaker.ActiveSpeakerUp:

                    activeSpeaker = ActiveSpeaker.ActiveSpeakerDown;
                    indexSpeakerUp += 2;
                    DisplayText();
                    randomSoundManagerSpeaking.StopSound();
                    randomSoundManagerSpeaking.RandomSoundWithSetAside();
                    break;

                case ActiveSpeaker.ActiveSpeakerDown:
                    activeSpeaker = ActiveSpeaker.ActiveSpeakerUp;
                    indexSpeakerDown += 2;
                    DisplayText();
                    //randomSoundManagerSpeaking.StopSound();
                    randomSoundManagerSpeaking.RandomSoundWithSetAside();
                    break;

            }
        }
    }


    public void ChangeStory()
    {
        StopAllCoroutines();
        activeSpeaker = ActiveSpeaker.ActiveSpeakerUp;
        randomStoryIndex = UnityEngine.Random.Range(0, storyIndexList.Count);
        //print(randomStoryIndex);
        randomStory = storyIndexList[randomStoryIndex];//c'est la LIGNE de l'histoire
        storyIndexList.RemoveAt(randomStoryIndex);
        
        
        indexSpeakerUp = randomStory;
        indexSpeakerDown = randomStory + 1;//psq le locuteur du bas commence une ligne en dessous
        print("randomStory =" + randomStory);
        textSpeedSpeakerUp = float.Parse(storyGrid[7, indexSpeakerUp]);
        textSpeedSpeakerDown = float.Parse(storyGrid[12, indexSpeakerDown]);
        textSpeedSpeakerUp = textSpeedSpeakerDown / 3.5f; // à retirer après testing
        textSpeedSpeakerDown = textSpeedSpeakerDown / 3.5f; // à retirer après testing
        fontManager.GivingTextFont(randomStory);
        trueAnswer= storyGrid[4, randomStory];
        storyDifficulty = int.Parse(storyGrid[1, randomStory]);
        totalStoryDuray = int.Parse(storyGrid[23, randomStory]);
        DisplayText();

    }
    public void DisplayText()
    {

        if (textSpeakerUp.text == "*Raccroche*")
        {
            StopAllCoroutines();
            CancelInvoke("ChangeSpeaker");
            textSpeakerUp.text = " ";
            textSpeakerDown.text = " ";
            print("Fin de l'histoire, appuyez sur ENTRER");
            activeSpeaker = ActiveSpeaker.NoActiveSpeaker;
            if (Input.GetKey(KeyCode.KeypadEnter))
            {
                ChangeStory();
            }

            //calculer score
        }

        if (textSpeakerDown.text == "*Raccroche*")
        {
            StopAllCoroutines();
            CancelInvoke("ChangeSpeaker");
            textSpeakerUp.text = " ";
            textSpeakerDown.text = " ";
            print("Fin de l'histoire");
            activeSpeaker = ActiveSpeaker.NoActiveSpeaker;
            //calculer score
        }

        switch (activeSpeaker)
        {
            case ActiveSpeaker.ActiveSpeakerUp:
                {
                   StopAllCoroutines();
                   StartCoroutine(TestTextDefile(textSpeakerUp, storyGrid[15, indexSpeakerUp], textSpeedSpeakerUp));
                   textSpeakerDown.text = " ";
                    
                    break;
                }

            case ActiveSpeaker.ActiveSpeakerDown:
                {
                    StopAllCoroutines();
                    StartCoroutine(TestTextDefile(textSpeakerDown, storyGrid[15, indexSpeakerDown], textSpeedSpeakerDown));
                    textSpeakerUp.text = " ";
                    
                    break;
                }
        }
    }


    public void GivenAnswer(bool isComradeButton)
    {
        
        if (isComradeButton == false)
        {
            preciseSoundManager.PlaySound("phonePickUp");
            randomSoundManagerGoulag.RandomSoundWithSetAside();
        }
        if (isComradeButton == true ^ trueAnswer == "Traître")
        {
            scoreCalculator.CalculateScore("Correct",storyDifficulty, totalStoryDuray);
        }
        else
        {
            scoreCalculator.CalculateScore("Incorrect",storyDifficulty, totalStoryDuray);
        }

        if (isComradeButton == true)
        {
            spriteChangerComrade.ChangeSprite();
        }

        else
        {
            spriteChangerGoulag.ChangeSprite();
        }
    
    }
}



 

