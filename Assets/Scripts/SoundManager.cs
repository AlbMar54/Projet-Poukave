using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Start is called before the first frame update
    private Dictionary<string, AudioSource> audios;
    public AudioClip Ambiance_theme;
    public AudioClip cartoon_phone_call;
    public AudioClip electronic_button_light;
    public AudioClip kiss;
    public AudioClip phone_inaudible_voice;
    public AudioClip phone_man_voice;
    public AudioClip phonePickUp;
    public AudioClip phoneDringDring;
    public AudioClip phone_interferences;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaySound(string soundName)
    {

    }
}
