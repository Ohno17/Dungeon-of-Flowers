using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "VoiceScriptableObject", menuName = "Scriptable Objects/VoiceScriptableObject")]
public class VoiceScriptableObject : ScriptableObject
{
    public List<AudioClip> voiceA; // Lyre
}
