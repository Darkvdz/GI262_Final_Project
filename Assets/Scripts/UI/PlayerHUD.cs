using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private Slider flashlightSlider;

    private void HealthUpdate(float value)
    {
        healthSlider.value = value / 100;
    }

    private void StaminaUpdate(float value)
    {
        staminaSlider.value = value / 100;
    }

    private void FlashlightBatteryUpdate(float value)
    {
        flashlightSlider.value = value / 100;
    }
}
