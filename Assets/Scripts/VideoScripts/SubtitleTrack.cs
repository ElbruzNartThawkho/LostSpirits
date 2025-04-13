using UnityEngine.Timeline;

[TrackColor(0.8f, 0.8f, 0.2f)] // Track'in Timeline'daki rengi
[TrackClipType(typeof(SubtitleClip))] // Bu track sadece SubtitleClip alabilir
public class SubtitleTrack : TrackAsset
{
    // Þu anda ekstra bir þey override etmiyoruz.
    // Gerekirse ileride özel Playable Mixer falan yazabiliriz.
}
