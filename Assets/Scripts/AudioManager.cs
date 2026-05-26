using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] AudioSource SFXSource;

    [Header("AudioClip")] 
    public AudioClip pawn;
    public AudioClip victory;

  public void PlaySFX(AudioClip clip)
{
    SFXSource.PlayOneShot(clip);
}
  
}


