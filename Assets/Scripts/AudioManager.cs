using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Plays the background music, the button click sound and the peel sound.
/// The menus play the menu music, the Game scene plays the game music (with a short fade between them).
/// It is in the Splash scene and stays alive in every scene after it.
/// The music volume and the sound volume are saved with PlayerPrefs.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public const string MusicVolumeKey = "MusicVolume";
    public const string SoundVolumeKey = "SoundVolume";

    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip musicClip;       // menu music
    [SerializeField] private AudioClip gameMusicClip;   // music while you play a level
    [SerializeField] private string gameScene = "Game";
    [SerializeField] private float fadeTime = 0.6f;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip peelClip;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float clickVolume = 0.8f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource peelSource;   // its own source, so every peel can sound a little higher or lower
    private float musicSetting = 1f;  // the Music slider
    private float fade = 1f;          // goes to 0 and back to 1 when the music changes
    private Coroutine change;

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
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // the Game scene has its own music, every other scene plays the menu music
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip wanted = scene.name == gameScene && gameMusicClip != null ? gameMusicClip : musicClip;
        if (wanted == musicSource.clip)
        {
            return;   // same music (for example when you play the level again): keep it going
        }
        if (change != null)
        {
            StopCoroutine(change);
        }
        change = StartCoroutine(ChangeMusic(wanted));
    }

    private IEnumerator ChangeMusic(AudioClip clip)
    {
        // unscaled time, so it still works when the game is paused
        while (fade > 0f)
        {
            fade = Mathf.Max(0f, fade - Time.unscaledDeltaTime / fadeTime);
            UpdateMusicVolume();
            yield return null;
        }
        musicSource.clip = clip;
        musicSource.Play();
        while (fade < 1f)
        {
            fade = Mathf.Min(1f, fade + Time.unscaledDeltaTime / fadeTime);
            UpdateMusicVolume();
            yield return null;
        }
        change = null;
    }

    /// <summary>0 = no music, 1 = full music.</summary>
    public void SetMusicVolume(float volume)
    {
        musicSetting = volume;
        UpdateMusicVolume();
    }

    private void UpdateMusicVolume()
    {
        musicSource.volume = musicVolume * musicSetting * fade;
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
