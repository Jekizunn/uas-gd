using System.Collections;
using System.Collections.Generic;
using UnityEngine;  
using UnityEngine.UI;

public class VolumeControl : MonoBehaviour
{
    public Slider volumeSlider;
    public AudioSource musicSource;

    // Start is called before the first frame update
    void Start()
    {
        if(volumeSlider!=null){
            volumeSlider.value=PlayerPrefs.GetFloat("musicVolume",1f);
            musicSource.volume=volumeSlider.value;

            volumeSlider.onValueChanged.AddListener(setVolume);
        }
    }

    public void setVolume(float volume){
        musicSource.volume=volume;
        PlayerPrefs.SetFloat("musicVolume",volume);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
