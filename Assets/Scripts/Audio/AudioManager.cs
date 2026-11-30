using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set;}
    public AudioData data;

    private GameObject audioPlayer;
    public AudioSource backgroundMusicAudio;
    public AudioSource backUIAudio;


    private void Awake()
    {
        audioPlayer = this.gameObject;
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else { Destroy(this.gameObject); }

        // CreateAudioPlayer();
    }

    private void Start()
    {
        foreach (AudioFlie audio_ in data.AudioList)
        {
            Debug.Log(audio_.Name.Trim().ToLower());
        }
    }

    #region Command
    public void PlayAudio(string name)
    {
        name = name.Trim().ToLower();
        var (audioFound_, index_) = FindAudio(name);
        if (audioFound_) { PlayTrack(name, index_); }
        else { Debug.LogError($"Audio {name} not found!"); }
    }
    #endregion

    #region Others (Process)

    private (bool,int) FindAudio(string name)
    {
        int index_ = -1;
        foreach (AudioFlie audio_ in data.AudioList)
        {
            index_ += 1;
            if (audio_.Name.Trim().ToLower() == name)
            {
                return (true, index_);
            }
        }
        return (false, index_);
    }

    private void PlayTrack(string name, int index_)
    {
        switch (data.AudioList[index_].Type)
        {
            case AudioType.MusicBackground:
                PlayBackground(index_);
                break;
            case AudioType.SFX:
                playSFX(index_);
                break;
            case AudioType.UI:
                PlayUI(index_);
                break;
            default:
                Debug.LogError($"What is this AUDIO TYPE. ({name})");
                break;
        }
    }

    private void PlayBackground(int index)
    {
        AudioSource audio_ = backUIAudio.GetComponent<AudioSource>();
        audio_.Stop();
        audio_.clip = data.AudioList[index].AudioClip;
        audio_.volume = data.GlobalVolume;
        audio_.loop = true;
        audio_.Play();
    }

    private void playSFX(int index)
    {
        AudioSource audio_ = audioPlayer.AddComponent<AudioSource>();
        audio_.clip = data.AudioList[index].AudioClip;
        audio_.volume = data.GlobalVolume;
        audio_.Play();

        DestroyAudio(audio_);
    }

    private void PlayUI(int index)
    {
        AudioSource audio_ = backgroundMusicAudio.GetComponent<AudioSource>();
        audio_.Stop();
        audio_.clip = data.AudioList[index].AudioClip;
        audio_.volume = data.GlobalVolume;
        audio_.Play();
    }

    private IEnumerator DestroyAudio(AudioSource audio_)
    {
        while (audio_.isPlaying && audio_ != null)
        {
            yield return new WaitForSeconds(1f);
        }
        Destroy(audio_);
    }

    private void CreateAudioPlayer()
    {
        audioPlayer = new GameObject("Audio Player");

        if (backgroundMusicAudio == null)
        {
            backgroundMusicAudio = audioPlayer.AddComponent<AudioSource>();
        }

        if (backUIAudio == null)
        {
            backUIAudio = audioPlayer.AddComponent<AudioSource>();
        }
    }

    #endregion
}
