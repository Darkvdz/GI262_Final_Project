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

    private void OnDisable()
    {
        if (Player.Instance != null && Player.Instance.input != null)
        {
            Player.Instance.input.PauseEvent -= OnPause;
        }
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

    private void Start()
    {
        if (Player.Instance != null && Player.Instance.input != null)
        {
            Player.Instance.input.PauseEvent += OnPause;
        }
    }


    public void Die()
    {
        dieUI.gameObject.SetActive(true);
    }

    public void OnPause()
    {
        if (Pause == null) return;

        bool isOpening = !Pause.activeSelf;
        Pause.SetActive(isOpening);

        if (isOpening)
        {
            Time.timeScale = 0f;
        }
        else
        {
            bool isDialogueOpen = DialogueUI.Instance != null && DialogueUI.Instance.IsDialogueOpen;
            if (!isDialogueOpen)
            {
                Time.timeScale = 1f;
            }
        }
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadMainMenuScene();
        }
    }
}
