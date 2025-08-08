using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [Header("Volume Settings")]
    [Range(0, 1)] public float musicVolume = 1f;
    [Range(0, 1)] public float effectVolume = 1f;
    public static MusicManager I;           // singleton
    public AudioClip soundtrack;            // drag your clip here
    public AudioClip loopingEffect;         // drag your new looping sound here
    private AudioSource musicSource;
    private AudioSource effectSource;       // separate source for the new sound
    private bool effectShouldPlay = false;  // track effect state

    void Awake()
    {
        if (I != null && I != this)         // prevent duplicates
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        DontDestroyOnLoad(gameObject);      // survive scene loads

        // Set up music source
        musicSource = gameObject.GetComponent<AudioSource>();
        if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();

        musicSource.clip = soundtrack;
        musicSource.loop = true;
        musicSource.ignoreListenerPause = true;
        musicSource.Play();

        // Set up separate effect source
        effectSource = gameObject.AddComponent<AudioSource>();
        effectSource.clip = loopingEffect;
        effectSource.loop = true;
        effectSource.ignoreListenerPause = true;
    }

    void Update()
    {
        musicSource.volume = musicVolume;
        effectSource.volume = effectVolume;
    }

    // Call this to toggle your new looping effect
    public void ToggleLoopingEffect()
    {
        effectShouldPlay = !effectShouldPlay;

        if (effectShouldPlay && !effectSource.isPlaying)
        {
            effectSource.Play();
        }
        else if (!effectShouldPlay)
        {
            effectSource.Stop();
        }
    }

    // Call this to explicitly set the effect state
    public void SetLoopingEffect(bool shouldPlay)
    {
        effectShouldPlay = shouldPlay;

        if (effectShouldPlay && !effectSource.isPlaying)
        {
            effectSource.Play();
        }
        else if (!effectShouldPlay)
        {
            effectSource.Stop();
        }
    }

    // Call this to check if effect is playing
    public bool IsEffectPlaying()
    {
        return effectSource.isPlaying;
    }
}