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
    private DialogueSequen InteractNpcSequen;

    private List<Button> activeButtons = new List<Button>();

    public void Setup(DialogueSequen sequen)
    {
        InteractNpcSequen = sequen;
        DialogueNode currentNode = InteractNpcSequen.tree.rootNode;
        ShowDialogue(currentNode);

        dialoguePanel.SetActive(true);
        gameObject.SetActive(true);
        closeButtonDialogue.SetActive(false);
    }
    private void Update()
    {
        if (!dialoguePanel.activeSelf || InteractNpcSequen == null) return;

        if (Keyboard.current != null && (Keyboard.current.enterKey.wasPressedThisFrame))
        { 
            var node = InteractNpcSequen.currentNode;

            if (node.nexts.Count == 1)
            {
                InteractNpcSequen.SelectChoice(0);
            }
            else if (node.nexts.Count == 0 && closeButtonDialogue.activeSelf)
            {
                HideDialogue();
            }
        }
    }

    public void ShowDialogue(DialogueNode node)
    {
        InteractNpcSequen.currentNode = node;
        npcText.text = node.text;
        ClearChoices();

        var choices = new List<string>(node.nexts.Keys);

        if (choices.Count > 1)
        {
            for (int i = 0; i < choices.Count; i++)
            {
                string choiceText = choices[i];
                CreateChoiceButton(choiceText, i);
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
        InteractNpcSequen.SelectChoice(index);
    }

    public void ShowCloseButtonDialog()
    {
        closeButtonDialogue.gameObject.SetActive(true);
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
        ClearChoices();
    }

}
