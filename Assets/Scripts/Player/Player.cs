using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(FlashLight))]
[RequireComponent(typeof(PlayerAnimation))]

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    public InputReader input { get; private set; }
    public FlashLight flashLight { get; private set; }
    private PlayerHUD HUD;
    private PlayerAnimation anim;

    private Rigidbody2D rb;


    [Header("Settings")]
    [SerializeField] private float maxHealth = 100f;
    public float CurrentHealth { get; private set; }

    [SerializeField] private float maxStamina = 100f;
    public float CurrentStamina { get; private set; }

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float staminaDrain = 10f;
    [SerializeField] private float staminaAdd = 10f;

    [SerializeField] private float runSpeedMultiplierWhenRun = 1.5f;
    [SerializeField] private float runSpeedMultiplierWhenCrouch = 0.5f;

    [Header("Staus")]
    private bool isHide = false;
    public bool canMove = true;
    public bool haveNumber = true;

    [Header("Component")]
    public GameObject PlayerOBJ;


    public bool forceCrouch;
    public bool isCrouch => input.CrouchValue;
    public bool isRun => input.RunValue;

    private void Awake()
    {
        Instance = this;

        //UIManager UIManager_ = UIManager.Instance;
        //if (UIManager_ != null) { HUD = UIManager_.HUD; }

        anim = GetComponent<PlayerAnimation>();

        input = GetComponent<InputReader>();
        flashLight = GetComponent<FlashLight>();

        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        CurrentHealth = maxHealth;
        CurrentStamina = maxStamina;
    }

    private void Start()
    {
        if (UIManager.Instance != null)
        {
            HUD = UIManager.Instance.HUD;
        }
    }

    private void Update()
    {
        //print($"hide : {isHide}");

        if (canMove)
        {
            Move();
        }
        else 
        {
            rb.linearVelocity = Vector3.zero;
        }

        if (!input.RunValue)
        {
            CurrentStamina = Mathf.Clamp(CurrentStamina + staminaAdd * Time.deltaTime, 0, maxStamina);
            UIManager.Instance.HUD.StaminaUpdate(CurrentStamina);
        }

        Debug.Log(CurrentStamina);
    }

    #region Movement

    private void Move()
    {
        float speed_ = moveSpeed;

        if (input.RunValue && !forceCrouch && CurrentStamina - staminaDrain * Time.deltaTime >= 0)
        {
            speed_ *= runSpeedMultiplierWhenRun;
            CurrentStamina = Mathf.Clamp(CurrentStamina - staminaDrain * Time.deltaTime, 0, maxStamina);
            UIManager.Instance.HUD.StaminaUpdate(CurrentStamina);
        }
        else if (input.CrouchValue || forceCrouch)
        {
            speed_ *= runSpeedMultiplierWhenCrouch;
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
        print(CurrentHealth);
        HUD.HealthUpdate(CurrentHealth);
        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            print("player die");
            Die();
        }
    }

    private void Die()
    {
        UIManager.Instance.Die();
    }

    public void Heal(float healAmout) 
    {
        CurrentHealth += healAmout;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, maxHealth);
        HUD.HealthUpdate(CurrentHealth);
    }

    public void Respawn()
    {
        gameObject.transform.position = GameManager.Instance.lastCheckPoint.position;
        ResetStats();
    }

    public void ResetStats()
    {
        CurrentHealth = maxHealth;
        CurrentStamina = maxStamina;
        flashLight.currentbattery = flashLight.batteryAmount;
    }


    #endregion


}
