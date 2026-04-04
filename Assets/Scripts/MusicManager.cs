using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static float notPlayVolume = 0.3f;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip bossMusic;
    [SerializeField] private float volumeLerpSpeed = 0.9f;
    [SerializeField] private float silenceDelay = 1f;

    private static float currentVolume = 0f;
    private static float targetVolume = 1f;
    private static float lastCalledShouldNotPlayTime = 0f;
    private static float lastCalledShouldPlayBossTime = 0f;
    private bool shouldResetMusic = false;
    private bool bossMusicActivated = false;
    private AudioClip floorMusic;

    void Start()
    {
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
        if (floorMusic == null) return;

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
                musicSource.clip = floorMusic;
                musicSource.Play();
                shouldResetMusic = false;
                bossMusicActivated = false;
            }
        }
        
        if (bossMusicActivated && (Time.time - lastCalledShouldPlayBossTime > silenceDelay))
        {
            bossMusicActivated = false;
            shouldResetMusic = true;
            ShouldNotPlay();
        }
    }

    public static void ShouldNotPlay()
    {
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
