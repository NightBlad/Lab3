using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Clips")]
    public AudioClip shootClip;
    public AudioClip hitClip;
    public AudioClip deathClip;
    public AudioClip clickClip;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayShoot() => PlaySound(shootClip);
    public void PlayHit() => PlaySound(hitClip);
    public void PlayDeath() => PlaySound(deathClip);
    public void PlayClick() => PlaySound(clickClip);

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning($"AudioClip is missing for sound!");
        }
    }
}
