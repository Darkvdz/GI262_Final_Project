using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(FlashLight))]

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    public InputReader input { get; private set; }
    public FlashLight flashLight { get; private set; }
    public UIManager UIManager_;
    private PlayerHUD HUD;

    private Rigidbody2D rb;

    [Header("Settings")]
    [SerializeField] private float maxHealth = 100f;
    public float CurrentHealth { get; private set; }

    [SerializeField] private float maxStamina = 100f;
    public float CurrentStamina { get; private set; }

    [SerializeField] private float moveSpeed = 5f;

    [SerializeField] private bool isCrouch = false;

    [Header("Staus")]
    private bool isHide = false;


    private void Awake()
    {
        Instance = this;

        UIManager_ = UIManager.Instance;
        HUD = UIManager_.HUD;

        input = GetComponent<InputReader>();
        flashLight = GetComponent<FlashLight>();

        rb = GetComponent<Rigidbody2D>();

        CurrentHealth = maxHealth;
        CurrentStamina = maxStamina;
    }

    private void Update()
    {
        Crouch();
        Move();
    }

    #region Movement

    private void Move()
    {
        rb.linearVelocity = input.MoveValue * moveSpeed;
    }

    private void Crouch()
    {
        isCrouch = input.CrouchValue;
    }

    private void Runnning()
    {
        throw new System.NotImplementedException();
    }

    #endregion

    #region Hide Set

    public void SetPlayerHide(bool status) 
    {
        isHide = status;
    }

    #endregion

}
