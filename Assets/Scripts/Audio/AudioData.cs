using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "AudioData", menuName = "Data/AudioData")]
public class AudioData : ScriptableObject
{
    public List<AudioFlie> BackGroundMusicList = new List<AudioFlie>();
    public List<AudioFlie> UIList = new List<AudioFlie>();
    public List<AudioFlie> PlayerList = new List<AudioFlie>();
    public List<AudioFlie> SFXList = new List<AudioFlie>();
    public List<AudioFlie> MonsterList = new List<AudioFlie>();

    // All audio mix
    public List<AudioFlie> AudioList = new List<AudioFlie>();

    [Header("Settings")]
    [Range(0,1)]
    public float GlobalVolume = 0.5f;
    
    private void OnEnable()
    {
        CombineAllLists();
    }

    [ContextMenu("Combine All Audio Lists")]
    public void CombineAllLists()
    {
        AudioList.Clear();
        AudioList.AddRange(BackGroundMusicList);
        AudioList.AddRange(UIList);
        AudioList.AddRange(PlayerList);
        AudioList.AddRange(SFXList);
        AudioList.AddRange(MonsterList);
    }
}
