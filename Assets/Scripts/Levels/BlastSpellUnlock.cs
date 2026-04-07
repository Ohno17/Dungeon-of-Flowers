using System.Collections;
using UnityEngine;

public class BlastSpellUnlock : MonoBehaviour, ITriggerable
{
    public IEnumerator Trigger()
    {
        SaveManager.currentSaveData.blastSpellUnlocked = true;
        yield break;
    }
}
