using UnityEngine;

public class MenuMusic : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip introMusic;  // plays first
    public AudioClip loopMusic;   // plays after

    private bool hasSwitched = false;

    void Start()
    {
        audioSource.clip = introMusic;
        audioSource.loop = false;      // intro should NOT loop
        audioSource.Play();
    }

    void Update()
    {
        // when intro finishes, swap to loop
        if (!audioSource.isPlaying && !hasSwitched)
        {
            hasSwitched = true;
            audioSource.clip = loopMusic;
            audioSource.loop = true;   // now loop the second track forever
            audioSource.Play();
        }
    }
}
