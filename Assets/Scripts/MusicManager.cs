using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip music;
    [SerializeField] private float volumeLerpSpeed = 0.9f;

    private static float currentVolume = 0f;

    void Start()
    {
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.Play();
    }

    void Update()
    {
        currentVolume = Mathf.Lerp(currentVolume, 1f, volumeLerpSpeed * Time.deltaTime);
        musicSource.volume = currentVolume;
    }

    public static void ShouldNotPlay()
    {
        currentVolume *= 0.9f;
    }
}
