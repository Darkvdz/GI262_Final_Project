using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Player UI")]
    public PlayerHUD HUD { get; private set; }
    public DieUI dieUI;
    public GameObject winUI;
    public GameObject Pause;

    [Header("Others UI")]
    public GameObject StorageUI;
    public GameObject Key1_UI;
    public GameObject Key2_UI;
    public GameObject Key3_UI;
    public GameObject Paper_UI;
    public GameObject Battery_UI;
    public GameObject Heal_UI;

    private void OnEnable()
    {
        Player.Instance.input.PauseEvent += OnPause;
    }

    private void OnDisable()
    {
        Player.Instance.input.PauseEvent -= OnPause;
    }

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

    public void OnPause()
    {
        if (Pause.activeSelf)
        {
            Pause.SetActive(false);
        }
        else
        {
            Pause.SetActive(true);
        }
    }
}
