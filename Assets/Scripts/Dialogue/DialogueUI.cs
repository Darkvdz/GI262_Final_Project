using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI npcText;
    public Transform choiceContainer;
    public Button choiceButtonPrefab;
    public GameObject closeButtonDialogue;

    private DialogueNode currentNode;
    private List<Button> activeButtons = new List<Button>();

    private void Start()
    {
        currentNode = DialogueNode.LoadConversations();

        dialoguePanel.SetActive(true);
        closeButtonDialogue.SetActive(false);
        ShowDialogue(currentNode);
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

        var choices = new List<string>(node.nexts.Keys);

        if (choices.Count > 1)
        {
            for (int i = 0; i < choices.Count; i++)
            {
                CreateChoiceButton(choices[i], i);
            }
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

}
