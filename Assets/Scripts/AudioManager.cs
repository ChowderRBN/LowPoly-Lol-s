using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource sfxSource;

    // Set master volume (affects both music & SFX)
    public void SetMasterVolume(float value)
    {
        musicSource.volume = value;
        sfxSource.volume = value;
    }

    // Set music volume only
    public void SetMusicVolume(float value)
    {
        musicSource.volume = value;
    }

    // Set SFX volume only
    public void SetSFXVolume(float value)
    {
        sfxSource.volume = value;
    }
}
