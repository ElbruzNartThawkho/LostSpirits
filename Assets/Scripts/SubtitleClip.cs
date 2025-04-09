using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Playables;

[System.Serializable]
public class SubtitleClip : PlayableAsset
{
    public LocalizedString subtitleLocalized;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var playable = ScriptPlayable<SubtitleBehaviour>.Create(graph);
        SubtitleBehaviour behaviour = playable.GetBehaviour();
        behaviour.subtitleLocalized = subtitleLocalized;
        return playable;
    }
}
