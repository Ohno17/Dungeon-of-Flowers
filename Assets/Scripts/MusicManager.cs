using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip music;
    [SerializeField] private float volumeLerpSpeed = 0.9f;
    [SerializeField] private float silenceDelay = 1f;

    private static float currentVolume = 0f;
    private static float targetVolume = 1f;
    private static float lastCalledShouldNotPlayTime = 0f;

    void Start()
    {
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.Play();
    }

    void Update()
    {
        currentVolume = Mathf.Lerp(currentVolume, targetVolume, volumeLerpSpeed * Time.deltaTime);
        musicSource.volume = currentVolume;

        if (Time.time - lastCalledShouldNotPlayTime > silenceDelay)
            targetVolume = 1;
    }

    public static void ShouldNotPlay()
    {
        targetVolume = 0;
        lastCalledShouldNotPlayTime = Time.time;
    }
}
