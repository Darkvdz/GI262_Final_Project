using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioData data;

    private GameObject audioPlayer;
    private AudioSource backgroundMusicAudio;
    private AudioSource backUIAudio;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
            if (data != null) data.CombineAllLists();
            CreateAudioPlayer();
        }
        else
        {
            Destroy(this.gameObject);
            return;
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

    private (bool, int) FindAudio(string name)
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
        if (backgroundMusicAudio == null) CreateAudioPlayer();

        backgroundMusicAudio.Stop();
        backgroundMusicAudio.clip = data.AudioList[index].AudioClip;
        backgroundMusicAudio.volume = data.GlobalVolume;
        backgroundMusicAudio.loop = true;
        backgroundMusicAudio.Play();
    }

    private void playSFX(int index)
    {
        if (audioPlayer == null) CreateAudioPlayer();

        AudioSource audio_ = audioPlayer.AddComponent<AudioSource>();
        audio_.clip = data.AudioList[index].AudioClip;
        audio_.volume = data.GlobalVolume;
        audio_.Play();

        StartCoroutine(DestroyAudio(audio_));
    }

    private void PlayUI(int index)
    {
        if (backUIAudio == null) CreateAudioPlayer();

        backUIAudio.Stop();
        backUIAudio.clip = data.AudioList[index].AudioClip;
        backUIAudio.volume = data.GlobalVolume;
        backUIAudio.Play();
    }

    private IEnumerator DestroyAudio(AudioSource audio_)
    {
        while (audio_ != null && audio_.isPlaying)
        {
            yield return new WaitForSecondsRealtime(1f);
        }

        if (audio_ != null)
        {
            Destroy(audio_);
        }
    }

    private void CreateAudioPlayer()
    {
        if (audioPlayer == null)
        {
            audioPlayer = new GameObject("Audio Player");
            audioPlayer.transform.SetParent(this.transform);
        }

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