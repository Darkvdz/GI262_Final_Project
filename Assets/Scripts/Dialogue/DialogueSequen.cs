using System.Collections.Generic;
using UnityEngine;

public class DialogueSequen : MonoBehaviour
{
    public DialogueTree tree;
    public DialogueNode currentNode;
    private DialogueUI dialogueUI;

    public void Start()
    {
        dialogueUI = GetComponent<DialogueUI>();
        LoadConversations();

        dialogueUI.Setup(this);
    }

    private void LoadConversations()
    {
        DialogueNode d1 = new DialogueNode("Dialogue1");
        DialogueNode d2 = new DialogueNode("Dialogue2");
        DialogueNode d3 = new DialogueNode("Dialogue3");
        DialogueNode d4 = new DialogueNode("Dialogue4");

        //Dialogue4 Choices Result
        DialogueNode result1 = new DialogueNode("You choose choice 1");
        DialogueNode result2 = new DialogueNode("You choose choice 2");
        DialogueNode result3 = new DialogueNode("You choose choice 3");
        DialogueNode result4 = new DialogueNode("You choose choice 4");

        d1.AddNext(d2, "Next");
        d2.AddNext(d3, "Next");
        d3.AddNext(d4, "Next");

        d4.AddNext(result1, "Choice 1");
        d4.AddNext(result2, "Choice 2");
        d4.AddNext(result3, "Choice 3");
        d4.AddNext(result4, "Choice 4");

        tree = new DialogueTree(d1);
    }

    public void SelectChoice(int index)
    {
        var choiceTextKeys = new List<string>(currentNode.nexts.Keys);

        if (index >= 0 && index < choiceTextKeys.Count)
        {
            string choiceKey = choiceTextKeys[index];
            currentNode = currentNode.nexts[choiceKey];

            if (currentNode.nexts.Count > 0)
            {
                dialogueUI.ShowDialogue(currentNode);
            }
            else
            {
                dialogueUI.ShowDialogue(currentNode);
                dialogueUI.ShowCloseButtonDialog();
            }
        }
    }
}