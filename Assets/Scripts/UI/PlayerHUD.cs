using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private Slider flashlightSlider;

    public void HealthUpdate(float value)
    {
        healthSlider.value = value / 100;
    }

    public void StaminaUpdate(float value)
    {
        staminaSlider.value = value / 100;
    }

    public void FlashlightBatteryUpdate(float value)
    {
        float setNewValue = 
        (value <= 75) ? 75 :
        (value <= 50) ? 50 :
        (value <= 25) ? 25 :
        (value <= 0) ? 0 : 100;

        flashlightSlider.value = setNewValue / 100;
    }
}
