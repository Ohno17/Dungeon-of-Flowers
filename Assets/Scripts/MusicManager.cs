using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip bossMusic;
    [SerializeField] private float volumeLerpSpeed = 0.9f;
    [SerializeField] private float silenceDelay = 1f;

    private static float currentVolume = 0f;
    private static float targetVolume = 1f;
    private static float lastCalledShouldNotPlayTime = 0f;
    private static float lastCalledShouldPlayBossTime = 0f;
    private bool shouldResetMusic = false;
    private bool bossMusicActivated = false;

    void Start()
    {
        bossMusic.LoadAudioData();
        
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.Play();
    }

    void Update()
    {
        currentVolume = Mathf.Lerp(currentVolume, targetVolume, volumeLerpSpeed * Time.deltaTime);
        musicSource.volume = currentVolume;

        if (Time.time - lastCalledShouldNotPlayTime > silenceDelay)
        {
            targetVolume = 1;
            if (shouldResetMusic)
            {
                musicSource.clip = music;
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
        targetVolume = 0;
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
