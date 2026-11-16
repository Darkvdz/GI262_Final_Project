using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    public PlayerHUD HUD { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else { Destroy(this.gameObject); }

        if (HUD == null) { HUD = FindAnyObjectByType<PlayerHUD>(); }
    }
}
