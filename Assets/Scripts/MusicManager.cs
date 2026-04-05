using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    public static float notPlayVolume = 0.3f;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip bossMusic;
    [SerializeField] private float volumeLerpSpeed = 0.9f;
    [SerializeField] private float silenceDelay = 1f;

    private static bool overridePause = false;
    private static float currentVolume = 0f;
    private static float targetVolume = 1f;
    private static float lastCalledShouldNotPlayTime = 0f;
    private static float lastCalledShouldPlayBossTime = 0f;
    private bool shouldResetMusic = false;
    private bool bossMusicActivated = false;
    private AudioClip floorMusic;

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

        bossMusic.LoadAudioData();
        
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
        if (GameManager.state == GameManager.GameState.PAUSE || overridePause)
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

        if (bossMusicActivated)
        {
            if (Time.time - lastCalledShouldPlayBossTime > silenceDelay)
            {
                bossMusicActivated = false;
                shouldResetMusic = true;
                ShouldNotPlay();
            }

            if (musicSource.time >= 96.875f)
            {
                musicSource.time = 21.935f;
            }
        }
    }

    public void BossDied()
    {
        bossMusicActivated = false;
        shouldResetMusic = true;
        musicSource.time = 96.875f;
        musicSource.loop = false;
    }

    public static void ShouldNotPlay()
    {
        if (Instance.bossMusicActivated) return;

        targetVolume = notPlayVolume;
        lastCalledShouldNotPlayTime = Time.time;
    }
    
    public void ShouldPlayBossMusic()
    {
        lastCalledShouldPlayBossTime = Time.time;
        if (bossMusicActivated) return;

        currentVolume = 0f;
        musicSource.clip = bossMusic;
        musicSource.Play();
        bossMusicActivated = true;
    }
}
