using UnityEngine;
using UnityEngine.EventSystems;

public class Heal : ItemBase, IPointerClickHandler
{
    [SerializeField] private float healAmount = 25f;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsDialogueOpen) return;

        Use();
    }

    public override void Use()
    {
        if (Player.Instance != null)
        {
            Player.Instance.Heal(healAmount);
            GameManager.Instance.currentStorage.haveHeal = false;
        }
    }

}
