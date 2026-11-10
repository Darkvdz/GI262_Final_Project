using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "AudioData", menuName = "Data/AudioData")]
public class AudioData : ScriptableObject
{
    [Header("List")]
    public List<AudioFlie> AudioList = new List<AudioFlie>();

    [Header("Settings")]
    [Range(0,1)]
    public float GlobalVolume = 0.5f;
}
