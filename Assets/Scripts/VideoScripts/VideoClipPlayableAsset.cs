using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.Video;

public class VideoClipPlayableAsset : PlayableAsset, ITimelineClipAsset
{
    public ExposedReference<UnityEngine.Video.VideoPlayer> videoPlayer;
    public VideoClip videoClip;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var playable = ScriptPlayable<VideoClipPlayableBehaviour>.Create(graph);
        var behaviour = playable.GetBehaviour();
        behaviour.videoPlayer = videoPlayer.Resolve(graph.GetResolver());
        behaviour.videoClip = videoClip;

        return playable;
    }

    public ClipCaps clipCaps => ClipCaps.None;
}
