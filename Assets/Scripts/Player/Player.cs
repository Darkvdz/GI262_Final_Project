using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(FlashLight))]

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    public InputReader input { get; private set; }
    public FlashLight flashLight { get; private set; }

    private Rigidbody2D rb;

    [Header("Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [SerializeField] private bool isCrouch = false;
    private void Awake()
    {
        Instance = this;
        input = GetComponent<InputReader>();
        flashLight = GetComponent<FlashLight>();

        rb = GetComponent<Rigidbody2D>();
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

    #endregion
}
