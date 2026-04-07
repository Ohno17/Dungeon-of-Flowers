using System.Collections;
using UnityEngine;

public class LampreyIntro : MonoBehaviour, ITriggerable
{
    [SerializeField] AudioClip music;
    public IEnumerator Trigger()
    {
        if (SaveManager.currentSaveData.lampreyBoss) yield break;
        SaveManager.currentSaveData.lampreyBoss = true;
        MusicManager.Instance.BossAlive(music, 0, 107f);
        Debug.Log("Lamprey");
        StartCoroutine(Thing());
        yield break;
    }

    IEnumerator Thing()
    {
        yield return new WaitForSeconds(10f);
        MusicManager.Instance.BossDied();
        yield break;
    }
}
