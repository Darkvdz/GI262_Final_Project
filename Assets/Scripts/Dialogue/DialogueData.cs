using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    [Header("Display Settings")]
    public bool showPortraits = true;

    [Header("Dialogue Content")]
    public List<DialogueLineData> dialogueLines = new List<DialogueLineData>();
}