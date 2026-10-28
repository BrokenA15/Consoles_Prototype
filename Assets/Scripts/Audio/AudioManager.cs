using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Mixer Global")]
    public AudioMixer mainMixer;

    public AudioSource musicSource;
    public AudioClip menuMusic;
    public AudioClip bossSelectorMusic;
    public AudioClip gameplayMusic;
    public AudioClip gameOverMusic;

    public AudioSource sfxSource;
    public AudioClip uiClickSound;
    public AudioClip uiHoverSound;
    public AudioClip buySound;
    public AudioClip chestOpenSound;
    public AudioClip rouletteSpinSound;
    public AudioClip weaponFireSound;
    public AudioClip skillUseSound;
    public AudioClip gameOverSfx;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadVolumeSettings();
    }

    public void SetMasterVolume(float volume)
    {
        float db = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;
        mainMixer.SetFloat("MasterVol", db);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetMusicVolume(float volume)
    {
        float db = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;
        mainMixer.SetFloat("MusicVol", db);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        float db = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;
        mainMixer.SetFloat("SFXVol", db);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    private void LoadVolumeSettings()
    {
        SetMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 0.75f));
        SetMusicVolume(PlayerPrefs.GetFloat("MusicVolume", 0.75f));
        SetSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 0.75f));
    }

    public void PlayMusic(string trackName)
    {
        AudioClip clipToPlay = null;

        if (trackName == "Menu") clipToPlay = menuMusic;
        else if (trackName == "BossSelector") clipToPlay = bossSelectorMusic;
        else if (trackName == "Game") clipToPlay = gameplayMusic;

        if (clipToPlay != null && musicSource.clip != clipToPlay)
        {
            musicSource.clip = clipToPlay;
            musicSource.Play();
        }
    }

    public void PlayMusicClip(AudioClip clipToPlay)
    {
        if (clipToPlay != null && musicSource.clip != clipToPlay)
        {
            musicSource.clip = clipToPlay;
            musicSource.Play();
        }
    }

    public void HandleGameOverAudio()
    {
        musicSource.Stop();
        PlaySFX(gameOverSfx);
        Invoke("PlayGameOverMusic", 1.2f);
    }

    private void PlayGameOverMusic()
    {
        musicSource.clip = gameOverMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void StartRouletteSpin()
    {
        if (sfxSource != null && rouletteSpinSound != null)
        {
            sfxSource.clip = rouletteSpinSound;
            sfxSource.loop = true;
            sfxSource.Play();
        }
    }

    public void StopRouletteSpin()
    {
        if (sfxSource != null && sfxSource.clip == rouletteSpinSound)
        {
            sfxSource.Stop();
            sfxSource.loop = false;
            sfxSource.clip = null;
        }
    }

    public void PauseSFX()
    {
        if (sfxSource != null)
        {
            sfxSource.Pause();
        }
    }

    public void ResumeSFX()
    {
        if (sfxSource != null)
        {
            sfxSource.UnPause();
        }
    }

    public void PlayUiClick() => PlaySFX(uiClickSound);
    public void PlayUiHover() => PlaySFX(uiHoverSound);
    public void PlayBuyAction() => PlaySFX(buySound);
    public void PlayChestOpen() => PlaySFX(chestOpenSound);
    public void PlayWeaponFire() => PlaySFX(weaponFireSound);
    public void PlaySkillUse() => PlaySFX(skillUseSound);
    public void PlayGameOverSfx() => PlaySFX(gameOverSfx);
}