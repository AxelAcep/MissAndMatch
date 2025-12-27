using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton pattern - PER SCENE
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("BGM Clips")]
    public AudioClip gameLoopBGM;
    public AudioClip mainMenuBGM;

    [Header("SFX Clips")]
    public AudioClip damageSFX;
    public AudioClip pickupKeySFX;
    public AudioClip unlockSFX;

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float bgmVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    void Awake()
    {
        // Simple singleton - PER SCENE, gak persist
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Setup audio sources
        if (bgmSource != null)
            bgmSource.volume = bgmVolume;
        if (sfxSource != null)
            sfxSource.volume = sfxVolume;

        Debug.Log("AudioManager initialized for scene: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        // Clear instance saat destroyed
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // ===== BGM FUNCTIONS =====
    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (bgmSource == null || clip == null) return;

        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.Play();
        Debug.Log("Playing BGM: " + clip.name);
    }

    public void StopBGM()
    {
        if (bgmSource != null)
            bgmSource.Stop();
    }

    public void PlayGameLoopBGM()
    {
        PlayBGM(gameLoopBGM, true);
    }

    public void PlayMainMenuBGM()
    {
        PlayBGM(mainMenuBGM, true);
    }

    // ===== SFX FUNCTIONS =====
    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayDamageSFX()
    {
        PlaySFX(damageSFX);
    }

    public void PlayPickupKeySFX()
    {
        PlaySFX(pickupKeySFX);
    }

    public void PlayUnlockSFX()
    {
        PlaySFX(unlockSFX);
    }

    // ===== VOLUME CONTROLS =====
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        if (bgmSource != null)
            bgmSource.volume = bgmVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
    }

    public void MuteBGM(bool mute)
    {
        if (bgmSource != null)
            bgmSource.mute = mute;
    }

    public void MuteSFX(bool mute)
    {
        if (sfxSource != null)
            sfxSource.mute = mute;
    }
}