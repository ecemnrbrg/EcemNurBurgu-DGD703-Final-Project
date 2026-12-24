using UnityEngine;

/// <summary>
/// Plays the background music, the button click sound and the peel sound.
/// It is in the Splash scene and stays alive in every scene after it.
/// The music volume and the sound volume are saved with PlayerPrefs.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public const string MusicVolumeKey = "MusicVolume";
    public const string SoundVolumeKey = "SoundVolume";

    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip peelClip;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float clickVolume = 0.8f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource peelSource;   // its own source, so every peel can sound a little higher or lower

    private void Awake()
    {
        // Only one AudioManager can live at a time
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.volume = clickVolume;

        peelSource = gameObject.AddComponent<AudioSource>();
        peelSource.playOnAwake = false;
        peelSource.volume = clickVolume;

        // Load the saved settings
        AudioListener.volume = 1f;
        SetMusicVolume(PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f));
        SetSoundVolume(PlayerPrefs.GetFloat(SoundVolumeKey, 1f));
        musicSource.Play();
    }

    /// <summary>0 = no music, 1 = full music.</summary>
    public void SetMusicVolume(float volume)
    {
        musicSource.volume = musicVolume * volume;
    }

    /// <summary>0 = no click and peel sounds, 1 = full.</summary>
    public void SetSoundVolume(float volume)
    {
        sfxSource.volume = clickVolume * volume;
        peelSource.volume = clickVolume * volume;
    }

    public void PlayClick()
    {
        if (clickClip != null)
        {
            sfxSource.PlayOneShot(clickClip);
        }
    }

    public void PlayPeel()
    {
        if (peelClip != null)
        {
            // a little higher or lower every time, so many peels in a row do not sound the same
            peelSource.pitch = Random.Range(0.94f, 1.08f);
            peelSource.PlayOneShot(peelClip);
        }
    }
}
