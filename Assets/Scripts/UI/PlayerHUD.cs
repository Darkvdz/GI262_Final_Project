using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Color originalColor;
    [SerializeField] private Color colorWhenDoAction;

    [Header("Assign")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private Slider flashlightSlider;
    [SerializeField] private Image runIcon;
    [SerializeField] private Image crouchIcon;

    private void OnValidate()
    {
        runIcon.color = originalColor;
        crouchIcon.color = originalColor;
    }

    private void Update()
    {
        Running();
        Crouching();
    }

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
        (value >= 75) ? 100 :
        (value >= 50) ? 75 :
        (value >= 25) ? 50 :
        (value > 0) ? 25 : 0;
        

        flashlightSlider.value = setNewValue / 100;
    }

    public void Running()
    {
        if (Player.Instance.isRun)
        {
            runIcon.color = colorWhenDoAction;
        }
        else
        {
            runIcon.color = originalColor;
        }
    }

    public void Crouching()
    {
        if ((Player.Instance.isCrouch || Player.Instance.forceCrouch) && !Player.Instance.isRun)
        {
            crouchIcon.color = colorWhenDoAction;
        }
        else
        {
            crouchIcon.color = originalColor;
        }
    }
}
