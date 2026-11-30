using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct HealthPhaseSprites
{
    public Sprite frame1;
    public Sprite frame2;
}

public class HpFrameUI : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private Image borderImage;

    [Header("Animation Settings")]
    [SerializeField] private float frameInterval = 0.2f;

    [Header("Phase Sprites")]
    [SerializeField] private HealthPhaseSprites[] phases = new HealthPhaseSprites[4];

    private float timer = 0f;
    private bool useSecondFrame = false;
    private int currentPhaseIndex = -1;

    private void Awake()
    {
        if (borderImage == null) borderImage = GetComponent<Image>();
    }

    private void Update()
    {
        if (Player.Instance == null || borderImage == null) return;

        int phaseIndex = GetPhaseIndex(Player.Instance.CurrentHealth);

        if (phaseIndex < 0 || phaseIndex >= phases.Length)
        {
            if (borderImage.enabled) borderImage.enabled = false;
            currentPhaseIndex = -1;
            return;
        }

        if (!borderImage.enabled) borderImage.enabled = true;

        if (phaseIndex != currentPhaseIndex)
        {
            currentPhaseIndex = phaseIndex;
            timer = 0f;
            useSecondFrame = false;
            ApplySprite();
            return;
        }

        timer += Time.deltaTime;
        if (timer >= frameInterval)
        {
            timer = 0f;
            useSecondFrame = !useSecondFrame;
            ApplySprite();
        }
    }

    private int GetPhaseIndex(float health)
    {
        if (health > 80f) return -1;
        if (health > 60f) return 0;  
        if (health > 40f) return 1;  
        if (health > 20f) return 2; 
        return 3;
    }

    private void ApplySprite()
    {
        HealthPhaseSprites current = phases[currentPhaseIndex];
        borderImage.sprite = useSecondFrame ? current.frame2 : current.frame1;
    }
}