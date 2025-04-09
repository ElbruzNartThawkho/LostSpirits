using TMPro;
using UnityEngine;

public class SubtitleUI : MonoBehaviour
{
    public static SubtitleUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Sahneye yanlýþlýkla 2 tane geldiyse yok et
            return;
        }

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
