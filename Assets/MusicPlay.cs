using UnityEngine;

public class MusicPlay : MonoBehaviour
{
    public AudioSource sourceToPlay;
    public void PlayMusic()
    {
        sourceToPlay.Play();
    }
}
