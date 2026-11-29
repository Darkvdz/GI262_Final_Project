using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem;

[System.Serializable]
public struct CharacterPortrait
{
    public CharacterSpeaker character;
    public Image portraitImage;
}

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcText;
    public Transform choiceContainer;
    public Button choiceButtonPrefab;
    public GameObject closeButtonDialogue;

    [Header("Character Portraits")]
    public GameObject portraitContainer;
    public List<CharacterPortrait> portraits = new List<CharacterPortrait>();
    [Range(0f, 1f)] public float inactiveAlpha = 0.35f;

    [Header("Start Game Dialogue")]
    public bool playOnStart = true;
    public DialogueData startDialogueData;

    private DialogueNode currentNode;
    private List<Button> activeButtons = new List<Button>();
    private bool isShowingPortraits = true;

    public bool IsDialogueOpen => dialoguePanel.activeSelf;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (playOnStart && startDialogueData != null && startDialogueData.dialogueLines.Count > 0)
        {
            StartDialogue(startDialogueData);
        }
        else
        {
            dialoguePanel.SetActive(false);
            closeButtonDialogue.SetActive(false);
        }
    }

    private void Update()
    {
        if (!dialoguePanel.activeSelf || currentNode == null) return;

        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            if (currentNode.nexts.Count == 1)
            {
                OnChoiceSelected(0);
            }
            else if (currentNode.nexts.Count == 0 && closeButtonDialogue.activeSelf)
            {
                HideDialogue();
            }
        }
    }

    public void ShowDialogue(DialogueNode node)
    {
        currentNode = node;
        npcText.text = node.text;
        ClearChoices();

        UpdatePortraits(node.speaker); 

        var choices = new List<string>(node.nexts.Keys);

        if (choices.Count > 1)
        {
            closeButtonDialogue.SetActive(false);
            for (int i = 0; i < choices.Count; i++)
            {
                CreateChoiceButton(choices[i], i);
            }
        }
        else if (choices.Count == 0)
        {
            ShowCloseButtonDialog();
        }
        else
        {
            closeButtonDialogue.SetActive(false);
        }
    }

    private void UpdatePortraits(CharacterSpeaker activeSpeaker)
    {
        if (!isShowingPortraits) return;

        foreach (CharacterPortrait p in portraits)
        {
            if (p.portraitImage == null) continue;

            Color c = p.portraitImage.color;
            c.a = (p.character == activeSpeaker) ? 1f : inactiveAlpha;
            p.portraitImage.color = c;
        }
    }

    private void CreateChoiceButton(string text, int index)
    {
        Button newButton = Instantiate(choiceButtonPrefab, choiceContainer);
        newButton.GetComponentInChildren<TextMeshProUGUI>().text = text;
        newButton.onClick.AddListener(() => OnChoiceSelected(index));
        activeButtons.Add(newButton);
    }

    private void ClearChoices()
    {
        foreach (Button button in activeButtons)
        {
            Destroy(button.gameObject);
        }
        activeButtons.Clear();
    }

    private void OnChoiceSelected(int index)
    {
        DialogueNode nextNode = currentNode.GetNextNode(index);

        if (nextNode != null)
        {
            ShowDialogue(nextNode);

            if (currentNode.nexts.Count == 0)
            {
                ShowCloseButtonDialog();
            }
        }
    }

    public void ShowCloseButtonDialog()
    {
        closeButtonDialogue.SetActive(true);
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
        ClearChoices();
    }

    public void StartDialogue(DialogueData data)
    {
        if (data == null || data.dialogueLines == null || data.dialogueLines.Count == 0) return;

        isShowingPortraits = data.showPortraits;
        if (portraitContainer != null)
        {
            portraitContainer.SetActive(data.showPortraits);
        }

        currentNode = DialogueNode.LoadConversations(data.dialogueLines);
        dialoguePanel.SetActive(true);
        ShowDialogue(currentNode);
    }

}
