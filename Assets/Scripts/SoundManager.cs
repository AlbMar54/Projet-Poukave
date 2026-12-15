using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Start is called before the first frame update
    public AudioSource audiosource;
    public ListSoundDatas listSoundDatas;
       void Start()
    {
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
                audiosource.PlayOneShot(soundData.audioClip); //extrait le bon audioclip
                break; //pour pas qu'il continue à farfouiller
            }
        }
    }
}
