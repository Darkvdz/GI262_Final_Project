using System.Collections.Generic;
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
    [SerializeField] private float runSpeedMultiplier = 1.5f;

    [Header("Staus")]
    private bool isHide = false;

    [Header("Component")]
    public GameObject PlayerOBJ;


    public bool isCrouch => input.CrouchValue;
    public bool isRun => input.RunValue;

    private void Awake()
    {
        Instance = this;

        UIManager_ = UIManager.Instance;
        if (UIManager_ != null) { HUD = UIManager_.HUD; }

        input = GetComponent<InputReader>();
        flashLight = GetComponent<FlashLight>();

        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        CurrentHealth = maxHealth;
        CurrentStamina = maxStamina;
    }

    private void Update()
    {
        if (!isHide)
        {
            Move();
        }
    }

    #region Movement

    private void Move()
    {
        float speed_ = moveSpeed;

        if (input.RunValue)
        {
            speed_ *= runSpeedMultiplier;
        }
        rb.linearVelocity = input.MoveValue * speed_;
    }

    #endregion

    #region Hide Set

    public void SetPlayerHide(bool status) 
    {
        isHide = status;
    }

    public bool GetPlayerHide()
    {
        return isHide;
    }

    public void HidePlayer() 
    {
        PlayerOBJ.SetActive(!isHide);
    }

    #endregion

    #region Health Management

    public void TakeDamage(float damageAmount)
    {
        CurrentHealth -= damageAmount;

        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            Die();
        }
    }

    private void Die()
    {
        print("Player has died.");

    }


    #endregion


}
