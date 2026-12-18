using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class RandomSoundManager : MonoBehaviour
{
    // Start is called before the first frame update
    AudioSource audiosource;

    public ListSoundDatas randomGoulagList;
    List<int> randomList = new List<int>();
    int randomNumber;
    int setAsideNumber = -1;
    void Start()
    {
        audiosource = GetComponent<AudioSource>();
        for (int i = 0; i < randomGoulagList.listSoundDatas.Count; i++)
        {
            randomList.Add(i);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }






    public void RandomSoundWithSetAside()
    {
        //Get random audioclip in randomGoulagList

        randomNumber = UnityEngine.Random.Range(0, randomList.Count);
        int randomSoundDataIndex = randomList[randomNumber]; // ne pas confondre l'index aléatoire et le chiffre aléatoire qui lui est relié     

        if (setAsideNumber != -1)
        {
            randomList.Add(setAsideNumber);
        }

        setAsideNumber = randomSoundDataIndex;
        List<SoundDatas> listSoundDatas = randomGoulagList.listSoundDatas;
        SoundDatas randomSoundDatas = listSoundDatas[randomSoundDataIndex];
        AudioClip audioClipToPlay = randomSoundDatas.audioClip;

        audiosource.PlayOneShot(audioClipToPlay);
        print("index du Son : " + randomSoundDataIndex);
    }

    public void StopSound()
    {
        audiosource.Stop(); 
    }


 


}
