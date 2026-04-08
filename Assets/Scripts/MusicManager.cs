using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    public static float notPlayVolume = 0.3f;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private float volumeLerpSpeed = 0.9f;
    [SerializeField] private float silenceDelay = 1f;

    private float currentVolume = 0f;
    private float targetVolume = 1f;
    private float lastCalledShouldNotPlayTime = 0f;
    private float lastBossDiedTime = -1f;
    private float bossCurrOutroDuration = 0f;
    private bool shouldResetMusic = false;
    private bool bossMusicActivated = false;
    private AudioClip floorMusic;
    private int loopEndSamples;
    private int loopStartSamples;

    void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        notPlayVolume = 0.3f;

        GameManager.ChangeLevelEvent += OnLevelChanged;
        
        if (GameManager.floorInformation != null)
        {
            InitializeMusic(GameManager.floorInformation.music);
        }
    }

    void OnDestroy()
    {
        GameManager.ChangeLevelEvent -= OnLevelChanged;
    }

    private void OnLevelChanged(string oldLevel)
    {
        InitializeMusic(GameManager.floorInformation.music);
    }

    private void InitializeMusic(AudioClip newMusic)
    {
        if (floorMusic != newMusic)
        {
            floorMusic = newMusic;
            musicSource.clip = floorMusic;
            musicSource.loop = true;
            musicSource.Play();
        }

        targetVolume = 1f;
        bossMusicActivated = false;
        shouldResetMusic = false;
    }

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE)
        {
            musicSource.Pause();
            return;
        }
        else musicSource.UnPause();

        currentVolume = Mathf.Lerp(currentVolume, targetVolume, volumeLerpSpeed * Time.deltaTime);
        musicSource.volume = currentVolume;

        if (Time.time - lastCalledShouldNotPlayTime > silenceDelay)
        {
            targetVolume = 1;
            if (shouldResetMusic)
            {
                shouldResetMusic = false;
                bossMusicActivated = false;
                musicSource.loop = true;
                musicSource.clip = floorMusic;
                musicSource.Play();
            }
        }

        if (lastBossDiedTime >= 0f && Time.time - lastBossDiedTime > bossCurrOutroDuration)
        {
            lastBossDiedTime = -1f;
            shouldResetMusic = true;
        }

        if (bossMusicActivated && musicSource.timeSamples > loopEndSamples)
        {
            musicSource.timeSamples = loopStartSamples;
        }
    }

    public void BossAlive(AudioClip music, float loopStartTime, float loopEndTime)
    {
        if (bossMusicActivated) return;

        currentVolume = 0f;
        targetVolume = 1f;
        musicSource.volume = currentVolume;
        musicSource.clip = music;
        musicSource.Play();
        bossMusicActivated = true;
        loopStartSamples = (int)(loopStartTime * music.frequency);
        loopEndSamples = (int)(loopEndTime * music.frequency);
    }

    public void BossDied()
    {
        if (!bossMusicActivated) return;

        bossMusicActivated = false;
        lastBossDiedTime = Time.time;
        targetVolume = 1f;
        musicSource.timeSamples = loopEndSamples;
        musicSource.loop = false;
        bossCurrOutroDuration = (musicSource.clip.samples - loopEndSamples) / (float)musicSource.clip.frequency;
    }

    public void BossPass()
    {
        if (!bossMusicActivated) return;

        shouldResetMusic = false;
        bossMusicActivated = false;
        musicSource.loop = true;
        musicSource.clip = floorMusic;
        musicSource.Play();
    }

    public static void ShouldNotPlay()
    {
        if (Instance.bossMusicActivated) return;

        Instance.targetVolume = notPlayVolume;
        Instance.lastCalledShouldNotPlayTime = Time.time;
    }
}
