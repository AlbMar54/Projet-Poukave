using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreciseSoundManager : MonoBehaviour
{
    // Start is called before the first frame update
    public ListSoundDatas listSoundDatas;
    AudioSource audioSource;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        PlaySound("Ambiance_theme");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaySound(string soundName)
    {
        foreach (SoundDatas soundData in listSoundDatas.listSoundDatas)
        {
            if (soundData.name == soundName) //qd trouvé le bon
            {
                audioSource.PlayOneShot(soundData.audioClip); //extrait le bon audioclip
                break; //pour pas qu'il continue à farfouiller
            }
        }
    }

}
