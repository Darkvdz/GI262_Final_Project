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


}

public class DialogueTree
{
    public DialogueNode rootNode;
    public DialogueTree(DialogueNode rootNode)
    {
        this.rootNode = rootNode;
    }
}
