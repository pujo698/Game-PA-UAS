using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    public GameObject dialoguePanel;
    public TMP_Text npcName;
    public TMP_Text dialogueText;

    private void Awake()
    {
        Instance = this;
        dialoguePanel.SetActive(false);
    }

    public void Show(string npc, string text)
    {
        dialoguePanel.SetActive(true);
        npcName.text = npc;
        dialogueText.text = text;
    }

    public void Hide()
    {
        dialoguePanel.SetActive(false);
    }
}