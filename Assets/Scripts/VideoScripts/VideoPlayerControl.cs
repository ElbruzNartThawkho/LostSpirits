using UnityEngine;
using UnityEngine.Video;

public class VideoPlayerControl : MonoBehaviour
{
    public static VideoPlayerControl Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Sahneye yanlýþlýkla 2 tane geldiyse yok et
            return;
        }

        Instance = this;
        videoPlayer.SetDirectAudioVolume(0, PlayerPrefs.GetFloat("Volume", 1));
    }
    public VideoPlayer videoPlayer;     // Oynatýcý

    // Videoyu baþlatan fonksiyon
    public void PlayVideo(VideoClip videoClip)
    {
        if (videoPlayer == null) return;

        videoPlayer.clip = videoClip;   // Yeni video clipini ata
        //videoPlayer.SetDirectAudioVolume(0, PlayerPrefs.GetFloat("Volume", 1));
        videoPlayer.Play();
    }

    // Videoyu durduran fonksiyon
    public void PauseVideo()
    {
        videoPlayer.Pause();            // Video durdurulacak
    }

    public void OnVideoDone()
    {
        PixelCrushers.DialogueSystem.Sequencer.Message("VideoDone");
    }
}
