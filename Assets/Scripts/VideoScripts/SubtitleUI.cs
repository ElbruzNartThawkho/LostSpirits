using TMPro;
using UnityEngine;

public class SubtitleUI : MonoBehaviour
{
    public static SubtitleUI Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    [SerializeField] private TextMeshProUGUI subtitleText;

    public void ShowSubtitle(string text)
    {
        subtitleText.text = text;
        subtitleText.gameObject.SetActive(true);
    }

    public void HideSubtitle()
    {
        subtitleText.text = "";
        subtitleText.gameObject.SetActive(false);
    }
}
