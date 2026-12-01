using UnityEngine;
using UnityEngine.EventSystems;

public class Battery : ItemBase, IPointerClickHandler
{
    [SerializeField] private float energyAmount = 25f;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsDialogueOpen) return;
        Use();
    }

    public override void Use()
    {
        if (FlashLight.Instance != null)
        {
            if (GameManager.Instance.currentStorage != null)
            {
                GameManager.Instance.currentStorage.haveBattery = false;
            }
            else
            {
                throw new System.NotImplementedException("error Can't found currentStorage on Battery | Battery.cs");
            }

            FlashLight.Instance.RefillBattery(energyAmount);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAudio("เสียงแบต");
            }

            this.gameObject.SetActive(false);
        }
    }

}
