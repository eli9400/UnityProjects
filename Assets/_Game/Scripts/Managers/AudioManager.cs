using UnityEngine;

[DisallowMultipleComponent]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Optional Clips")]
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip buttonClip;
    [SerializeField] private AudioClip musicClip;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;

        if (musicClip != null)
        {
            musicSource.clip = musicClip;
            musicSource.volume = 0.35f;
            musicSource.Play();
        }
    }

    public void PlayCoin() => PlayOneShot(coinClip, 0.75f);
    public void PlayJump() => PlayOneShot(jumpClip, 0.9f);
    public void PlayHit() => PlayOneShot(hitClip, 1f);
    public void PlayUiClick() => PlayOneShot(buttonClip, 0.65f);

    private void PlayOneShot(AudioClip clip, float volume)
    {
        if (clip == null || sfxSource == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip, volume);
    }
}
