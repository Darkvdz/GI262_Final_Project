using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Interact Settings")]
    public float interactRadius = 2f;
    public Vector2 centerOffset; 

    [Header("Dialogue Data")]
    public DialogueData dialogueData;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }
    private Vector2 GetCenter()
    {
        Vector2 baseCenter = transform.position;

        if (spriteRenderer != null)
            baseCenter = spriteRenderer.bounds.center;
        else if (col != null)
            baseCenter = col.bounds.center;

        return baseCenter + centerOffset;
    }

    private Vector2 GetPlayerCenter()
    {
        SpriteRenderer playerSprite = Player.Instance.GetComponent<SpriteRenderer>();
        if (playerSprite != null) return playerSprite.bounds.center;

        Collider2D playerCol = Player.Instance.GetComponent<Collider2D>();
        if (playerCol != null) return playerCol.bounds.center;

        return Player.Instance.transform.position;
    }

    private void Update()
    {
        if (Player.Instance == null || DialogueUI.Instance == null) return;
        if (DialogueUI.Instance.IsDialogueOpen) return;

        float dist = Vector2.Distance(GetCenter(), GetPlayerCenter());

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

        Vector2 center = transform.position;
        if (TryGetComponent<SpriteRenderer>(out var s)) center = s.bounds.center;
        else if (TryGetComponent<Collider2D>(out var c)) center = c.bounds.center;

        Gizmos.DrawWireSphere(center + centerOffset, interactRadius);
    }
}