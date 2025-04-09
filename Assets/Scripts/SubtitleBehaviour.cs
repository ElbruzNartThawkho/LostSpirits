using UnityEngine.Localization;
using UnityEngine.Playables;

public class SubtitleBehaviour : PlayableBehaviour
{
    public LocalizedString subtitleLocalized;
    private SubtitleUI subtitleUI;

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if (subtitleUI == null)
            subtitleUI = SubtitleUI.Instance;

        if (subtitleUI != null && subtitleLocalized != null)
        {
            subtitleLocalized.StringChanged += subtitleUI.ShowSubtitle;
            subtitleLocalized.RefreshString();
        }
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if (subtitleUI == null)
            subtitleUI = SubtitleUI.Instance;

        if (subtitleUI != null && subtitleLocalized != null)
        {
            subtitleLocalized.StringChanged -= subtitleUI.ShowSubtitle;
            subtitleUI.HideSubtitle();
        }
    }
}
