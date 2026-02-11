using UnityEngine;

public class ButtonSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickClip;

    public void PlaySound()
    {
        audioSource.PlayOneShot(clickClip);
    }
}
