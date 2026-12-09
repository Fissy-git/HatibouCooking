using UnityEngine;

public class MenuSelectAudio : MonoBehaviour
{
     private AudioSource audioSource;

    public AudioClip[] seAudioClips;

    public void MenuSelectSEPlay(int i)
    {
        if (audioSource == null)
        {
            audioSource = this.gameObject.AddComponent<AudioSource>();
        }

        audioSource.clip = seAudioClips[i];
        audioSource.Play();
    }
}
