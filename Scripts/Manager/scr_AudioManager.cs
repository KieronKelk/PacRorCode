using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scr_AudioManager : MonoBehaviour
{
    public static scr_AudioManager instance;

    public FMOD.Studio.EventInstance music;
    public FMOD.Studio.EventInstance doorFailedToOpen;
    public FMOD.Studio.EventInstance doorSuccedToOpen;
    public FMOD.Studio.EventInstance buttonPress;
    public FMOD.Studio.EventInstance keyPickUp;
    public FMOD.Studio.EventInstance seenStinger;

    public float currentMusic, musicVolume;

    public void Awake()
    {
        // sets audio references
        instance = this;
        music = FMODUnity.RuntimeManager.CreateInstance("event:/All_Music");
        doorFailedToOpen = FMODUnity.RuntimeManager.CreateInstance("event:/DoorOpenFailSFX");
        doorSuccedToOpen = FMODUnity.RuntimeManager.CreateInstance("event:/DoorOpenSuccessSFX");
        buttonPress = FMODUnity.RuntimeManager.CreateInstance("event:/ButtonPressSFX");
        keyPickUp = FMODUnity.RuntimeManager.CreateInstance("event:/KeyPickUpSFX");
        seenStinger = FMODUnity.RuntimeManager.CreateInstance("event:/SpottedStinger");
        currentMusic = 0f;
        music.setParameterByName("CurrentMusic", currentMusic);
        musicVolume = 1f;
        music.setParameterByName("MusicVolume", musicVolume);
        music.start();
    }

    public void SetMusicParameter()
    {
        // sets music parameter
        music.setParameterByName("CurrentMusic", currentMusic);
    }
}
