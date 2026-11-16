using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Player UI")]
    public PlayerHUD HUD { get; private set; }
    public DieUI dieUI;

    [Header("Others UI")]
    public GameObject StorageUI;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else { Destroy(this.gameObject); }

        if (HUD == null) { HUD = FindAnyObjectByType<PlayerHUD>(); }
    }

    public void Die()
    {
        dieUI.gameObject.SetActive(true);
    }
}
