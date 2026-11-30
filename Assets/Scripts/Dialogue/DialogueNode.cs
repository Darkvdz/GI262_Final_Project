using UnityEngine;
using System.Collections.Generic;
public enum CharacterSpeaker
{
    None,       
    Player,
    FriendlyGhost
}

public enum DialogueAction
{
    None,
    Key,
    script
}

[System.Serializable]
public struct ChoiceData
{
    public string choiceButtonText;
    public CharacterSpeaker resultSpeaker;
    public string customSpeakerName;
    [TextArea(2, 5)]
    public string resultText;
    public bool canBack;
    public bool checkPaper;
    public DialogueAction action;
}

[System.Serializable]
public struct DialogueLineData
{
    public CharacterSpeaker speaker;
    public string customSpeakerName;
    [TextArea(2, 5)]
    public string text;
    public List<ChoiceData> choices;
    public bool checkPaper;
}

public class DialogueNode
{
    public string text;
    public CharacterSpeaker speaker;
    public string speakerName;
    public DialogueAction action;
    public Dictionary<string, DialogueNode> nexts = new Dictionary<string, DialogueNode>();

    public DialogueNode(string text, CharacterSpeaker speaker = CharacterSpeaker.None, string speakerName = "", DialogueAction action = DialogueAction.None) 
    {
        this.text = text;
        this.speaker = speaker;
        this.speakerName = speakerName;
        this.action = action;
        nexts = new Dictionary<string, DialogueNode>();
    }

    public void AddNext(DialogueNode next, string choiceText)
    {
        nexts[choiceText] = next;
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

    private static string ResolveSpeakerName(CharacterSpeaker speaker, string customName)
    {
        if (!string.IsNullOrEmpty(customName)) return customName;
        if (speaker == CharacterSpeaker.None) return "";
        return speaker.ToString();
    }

    #region Load Conver
    public static DialogueNode LoadConversations(List<DialogueLineData> lines)
    {
        if (lines == null || lines.Count == 0)
        {
            return new DialogueNode("Do not have Data");
        }

        List<DialogueNode> nodes = new List<DialogueNode>();
        for (int i = 0; i < lines.Count; i++)
        {
            string displayName = ResolveSpeakerName(lines[i].speaker, lines[i].customSpeakerName);
            nodes.Add(new DialogueNode(lines[i].text, lines[i].speaker, displayName));
        }

        for (int i = 0; i < lines.Count; i++)
        {
            DialogueNode currentNode = nodes[i];
            DialogueNode nextLineNode = (i + 1 < lines.Count) ? nodes[i + 1] : null;

            if (lines[i].choices == null || lines[i].choices.Count == 0)
            {
                if (nextLineNode != null)
                {
                    currentNode.AddNext(nextLineNode, "Next");
                }
            }
            else
            {
                foreach (ChoiceData choice in lines[i].choices)
                {
                    if (lines[i].checkPaper && choice.checkPaper != Player.Instance.haveNumber) 
                    {
                       continue; 
                    }

                    string resultName = ResolveSpeakerName(choice.resultSpeaker, choice.customSpeakerName);
                    DialogueNode resultNode = new DialogueNode(choice.resultText, choice.resultSpeaker, resultName, choice.action); 

                    if (choice.canBack)
                    {
                        resultNode.AddNext(currentNode, "Next");
                    }
                    else if (nextLineNode != null)
                    {
                        resultNode.AddNext(nextLineNode, "Next");
                    }
                    

                    currentNode.AddNext(resultNode, choice.choiceButtonText);
                }

            }
        }

        return nodes[0];
    }

    #endregion
}






