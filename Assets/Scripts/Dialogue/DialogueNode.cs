using UnityEngine;
using System.Collections.Generic;

public class DialogueNode
{
    public string text;
    public Dictionary<string, DialogueNode> nexts = new Dictionary<string, DialogueNode>();

    public DialogueNode(string text)
    {
        this.text = text;
        nexts = new Dictionary<string, DialogueNode>();

    }

    public void AddNext(DialogueNode next, string choiceText)
    {
        nexts.Add(choiceText, next);
    }

    public DialogueNode GetNextNode(int index)
    {
        var choiceTextKeys = new List<string>(nexts.Keys);

        if (index >= 0 && index < choiceTextKeys.Count)
        {
            string choiceKey = choiceTextKeys[index];
            return nexts[choiceKey];
        }

        return null;
    }

    public static DialogueNode LoadConversations()
    {
        DialogueNode d1 = new DialogueNode("Dialogue1");
        DialogueNode d2 = new DialogueNode("Dialogue2");
        DialogueNode d3 = new DialogueNode("Dialogue3");
        DialogueNode d4 = new DialogueNode("Dialogue4");

        // Dialogue4 Choices Result
        DialogueNode result1 = new DialogueNode("You choose choice 1");
        DialogueNode result2 = new DialogueNode("You choose choice 2");
        DialogueNode result3 = new DialogueNode("You choose choice 3");
        DialogueNode result4 = new DialogueNode("You choose choice 4");
        DialogueNode result5 = new DialogueNode("You choose choice 5");

        d1.AddNext(d2, "Next");
        d2.AddNext(d3, "Next");
        d3.AddNext(d4, "Next");

        result1.AddNext(d4, "Next");

        d4.AddNext(result1, "Choice 1");
        d4.AddNext(result2, "Choice 2");
        d4.AddNext(result3, "Choice 3");
        d4.AddNext(result4, "Choice 4");
        d4.AddNext(result5, "Choice 5");

        return d1; //--> RootNode
    }

}


