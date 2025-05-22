using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class DialogueProgressSaver : MonoBehaviour
{
    public DialogueSystemTrigger dialogueSystemTrigger;

    public DialogueSystemController dialogueSystemController;

    private void Start()
    {
        if (dialogueSystemController is not null)
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[PlayerPrefs.GetInt("SelectedLanguage", 0)];
            dialogueSystemController.SetLanguage(LocalizationSettings.AvailableLocales.Locales[PlayerPrefs.GetInt("SelectedLanguage", 0)].ToString());
            Debug.Log(LocalizationSettings.AvailableLocales.Locales[PlayerPrefs.GetInt("SelectedLanguage", 0)].ToString());
            dialogueSystemController.displaySettings.inputSettings.responseTimeout = PlayerPrefs.GetFloat("timeout", 15);
            StartConversationAtLastNode();
        }
    }
    private void Update()
    {
        if (DialogueManager.currentConversationState != null)
        {
            int currentNodeID = DialogueManager.currentConversationState.subtitle.dialogueEntry.id;
            SaveCurrentNode(currentNodeID);
        }
    }
    public void SaveCurrentNode(int nodeID)
    {
        if (PlayerPrefs.GetInt("LastNodeID", 0) != nodeID)
        {
            PlayerPrefs.SetInt("LastNodeID", nodeID);
            PlayerPrefs.Save();
            Debug.Log("Node ID Saved: " + nodeID);
        }
    }

    public void StartConversationAtLastNode()
    {
        int savedNodeID = PlayerPrefs.GetInt("LastNodeID", 0);
        dialogueSystemController.StartConversation(dialogueSystemTrigger.conversation, null, null, savedNodeID);
    }
}
