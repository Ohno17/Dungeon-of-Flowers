using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WakeUpCutsceneController : MonoBehaviour, ITriggerable
{
    private static readonly WaitForSeconds delay = new(0.3f);

    [SerializeField] private Image blindImage;
    [SerializeField] private GameObject ghost;
    private GridMover ghostMover;
    
    void Start()
    {
        if (SaveManager.currentSaveData.wakeUpCutscene)
        {
            Destroy(gameObject);
            return;
        }

        ghostMover = ghost.GetComponent<GridMover>();
        blindImage.color = Color.white;
        blindImage.gameObject.SetActive(true);

        StartCoroutine(Trigger());
    }

    public IEnumerator Trigger()
    {
        SaveManager.currentSaveData.wakeUpCutscene = true;
        GameManager.inputActions.Player.Disable();

        MusicManager.notPlayVolume = 0f;

        Coroutine walk = StartCoroutine(WalkAway());

        float startTime = Time.time;

        while ((Time.time - startTime) < 7)
        {
            if (GameManager.state == GameManager.GameState.PAUSE) yield return null;

            MusicManager.ShouldNotPlay();
            PlayerHealthDisplay.Hide();

            blindImage.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0f, (Time.time - startTime) / 7));
            yield return null;
        }

        StopCoroutine(walk);

        MusicManager.notPlayVolume = 0.3f;

        GameManager.inputActions.Player.Enable();
        Destroy(gameObject);
    }

    IEnumerator WalkAway()
    {
        for (int i = 0; i < 5; i++)
        {
            yield return delay;
        }

        for (int i = 0; i < 10; i++)
        {
            ghostMover.Move(new(1, 0));
            yield return delay;
        }

        for (int i = 0; i < 5; i++)
        {
            yield return delay;
        }

        for (int i = 0; i < 3; i++)
        {
            ghostMover.Move(new(1, 0));
            yield return delay;
        }
    }
}
