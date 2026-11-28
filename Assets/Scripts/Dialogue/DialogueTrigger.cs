using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Interact Settings")]
    public float interactRadius = 2f;

    [Header("Dialogue Data")]
    public DialogueData dialogueData;

    private void Update()
    {
        if (Player.Instance == null || DialogueUI.Instance == null) return;
        if (DialogueUI.Instance.IsDialogueOpen) return;

        float dist = Vector2.Distance(transform.position, Player.Instance.transform.position);

        if (dist <= interactRadius && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            TriggerDialogue();
        }
    }

    public void TriggerDialogue()
    {
        if (DialogueUI.Instance != null && dialogueData != null)
        {
            DialogueUI.Instance.StartDialogue(dialogueData);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}