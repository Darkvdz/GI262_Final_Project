using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.VFX;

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
    public TextMeshProUGUI speakerNameText;
    public TextMeshProUGUI npcText;
    public Transform choiceContainer;
    public Button choiceButtonPrefab;

    [Header("Character Portraits")]
    public GameObject portraitContainer;
    public List<CharacterPortrait> portraits = new List<CharacterPortrait>();
    public Color activeColor = Color.white;
    public Color inactiveColor = new Color(0.45f, 0.45f, 0.45f, 1f);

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
        }
    }

    private void Update()
    {
        if (!dialoguePanel.activeSelf || currentNode == null) return;

        if (UIManager.Instance != null && UIManager.Instance.Pause != null && UIManager.Instance.Pause.activeSelf) return;

        bool enterPressed = Keyboard.current != null &&
            (Keyboard.current.enterKey.wasPressedThisFrame ||
             Keyboard.current.numpadEnterKey.wasPressedThisFrame);

        bool leftClickPressed = Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame;

        if (enterPressed || leftClickPressed)
        {
            if (currentNode.nexts.Count == 1)
            {
                OnChoiceSelected(0);
            }
            else if (currentNode.nexts.Count == 0)
            {
                HideDialogue();
            }
        }
    }

    #region Show Dialogue
    public void ShowDialogue(DialogueNode node)
    {
        currentNode = node;
        npcText.text = node.text;

        if (speakerNameText != null)
        {
            speakerNameText.text = node.speakerName;
        }

        ClearChoices();
        UpdatePortraits(node.speaker);

        if (node.action != DialogueAction.None)
        {
            Action(node.action);
        }

        var choices = new List<string>(node.nexts.Keys);

        if (choices.Count > 1)
        {
            for (int i = 0; i < choices.Count; i++)
            {
                CreateChoiceButton(choices[i], i);
            }
        }
    }
    #endregion

    #region Portrait
    private void UpdatePortraits(CharacterSpeaker activeSpeaker)
    {
        if (!isShowingPortraits) return;

        foreach (CharacterPortrait p in portraits)
        {
            if (p.portraitImage == null) continue;

            p.portraitImage.color = (p.character == activeSpeaker) ? activeColor : inactiveColor;
        }
    }
    #endregion

    #region Method Dialogue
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
        }
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
        Time.timeScale = 1f;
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
        Time.timeScale = 0f;
        ShowDialogue(currentNode);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Time.timeScale = 1f;
        }
    }
    #endregion

    #region Action Method

    private void Action(DialogueAction action)
    {
        switch (action)
        {
            case DialogueAction.Key:

                break;
            case DialogueAction.script:

                PuzzleNumber();

                break;

        }
    }

    #endregion


    #region Puzzle

    private bool alreadyPuzzle = false;

    private void PuzzleNumber()
    {
        if (Player.Instance.haveNumber)
        {
            if (!alreadyPuzzle)
            {
                alreadyPuzzle = true;
                GetKey();
            }
        }
    }

    private void GetKey()
    {
        UIManager.Instance.StorageUI.SetActive(true);
        UIManager.Instance.Key2_UI.SetActive(true);
        Player.Instance.canMove = false;
    }


    #endregion

}
