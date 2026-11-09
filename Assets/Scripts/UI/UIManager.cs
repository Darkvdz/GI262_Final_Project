using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    public PlayerHUD HUD { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
}
