using UnityEngine.Timeline;

[TrackColor(0.2f, 0.5f, 0.8f)] // Mavi
[TrackClipType(typeof(VideoClipPlayableAsset))]
[TrackBindingType(typeof(UnityEngine.Video.VideoPlayer))]
public class VideoTrack : TrackAsset
{

}
