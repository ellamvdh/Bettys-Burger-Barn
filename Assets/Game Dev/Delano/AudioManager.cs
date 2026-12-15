using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    const string MusicVolumeKey = "MusicVolume";
    const string SfxVolumeKey = "SfxVolume";

    [Header("Music")]
    [SerializeField] MusicTrack startingMusic;
    [SerializeField, Min(0f)] float musicFadeTime = 1f;

    [Header("Sound Effects")]
    [SerializeField, Min(1)] int sfxSourceCount = 16;

    [Header("Default Volumes (first launch)")]
    [SerializeField, Range(0f, 1f)] float defaultMusicVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] float defaultSfxVolume = 0.5f;

    [field: SerializeField] public float MusicVolume { get; private set; }
    [field: SerializeField] public float SfxVolume { get; private set; }
    public MusicTrack CurrentTrack { get; private set; }

    AudioSource[] musicSources;   
    int activeMusicIndex;
    AudioSource[] sfxSources;
    int nextSfxIndex;
    Coroutine musicFade;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, defaultMusicVolume);
        SfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, defaultSfxVolume);

        musicSources = new AudioSource[2];
        for (int i = 0; i < musicSources.Length; i++)
        {
            musicSources[i] = CreateSource($"Music {i}");
            musicSources[i].loop = true;
        }

        sfxSources = new AudioSource[sfxSourceCount];
        for (int i = 0; i < sfxSources.Length; i++)
            sfxSources[i] = CreateSource($"SFX {i}");
    }

    void Start()
    {
        if (CurrentTrack == null && startingMusic != null)
            PlayMusic(startingMusic);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) PlayerPrefs.Save();
    }

    void OnApplicationQuit() => PlayerPrefs.Save();

    AudioSource CreateSource(string sourceName)
    {
        var go = new GameObject(sourceName);
        go.transform.SetParent(transform);
        var source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        return source;
    }

    public void PlayMusic(MusicTrack track)
    {
        if (track == null || track.clip == null)
        {
            StopMusic();
            return;
        }
        if (track == CurrentTrack) return;

        CurrentTrack = track;

        AudioSource from = musicSources[activeMusicIndex];
        activeMusicIndex = 1 - activeMusicIndex;
        AudioSource to = musicSources[activeMusicIndex];

        to.clip = track.clip;
        to.loop = track.loop;
        to.volume = 0f;
        to.Play();

        StartMusicFade(from, to);
    }

    public void StopMusic()
    {
        CurrentTrack = null;
        StartMusicFade(musicSources[activeMusicIndex], null);
    }

    void StartMusicFade(AudioSource from, AudioSource to)
    {
        if (musicFade != null) StopCoroutine(musicFade);
        musicFade = StartCoroutine(FadeMusic(from, to));
    }

    IEnumerator FadeMusic(AudioSource from, AudioSource to)
    {
        float fromStart = from != null ? from.volume : 0f;
        float t = 0f;

        while (t < musicFadeTime)
        {

            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / musicFadeTime);

            if (from != null) from.volume = Mathf.Lerp(fromStart, 0f, k);
            if (to != null) to.volume = Mathf.Lerp(0f, TargetMusicVolume(), k);
            yield return null;
        }

        if (from != null)
        {
            from.Stop();
            from.volume = 0f;
        }
        if (to != null) to.volume = TargetMusicVolume();
        musicFade = null;
    }

    float TargetMusicVolume() => CurrentTrack != null ? CurrentTrack.volume * MusicVolume : 0f;

    public void PlaySfx(SoundEffect sfx)
    {
        AudioSource source = PrepareSfx(sfx);
        if (source == null) return;

        source.spatialBlend = 0f;
        source.transform.localPosition = Vector3.zero;
        source.Play();
    }

    public void PlaySfx(SoundEffect sfx, Vector3 position)
    {
        AudioSource source = PrepareSfx(sfx);
        if (source == null) return;

        source.spatialBlend = sfx.spatialBlend;
        source.transform.position = position;
        source.Play();
    }

    AudioSource PrepareSfx(SoundEffect sfx)
    {
        if (sfx == null) return null;
        AudioClip clip = sfx.GetRandomClip();
        if (clip == null) return null;

        AudioSource source = GetFreeSfxSource();
        source.clip = clip;
        source.volume = sfx.volume * SfxVolume;
        source.pitch = sfx.GetRandomPitch();
        return source;
    }

    AudioSource GetFreeSfxSource()
    {
        for (int i = 0; i < sfxSources.Length; i++)
        {
            int index = (nextSfxIndex + i) % sfxSources.Length;
            if (!sfxSources[index].isPlaying)
            {
                nextSfxIndex = (index + 1) % sfxSources.Length;
                return sfxSources[index];
            }
        }

        AudioSource oldest = sfxSources[nextSfxIndex];
        nextSfxIndex = (nextSfxIndex + 1) % sfxSources.Length;
        return oldest;
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);

        if (musicFade == null)
            musicSources[activeMusicIndex].volume = TargetMusicVolume();
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, SfxVolume);
    }
}
