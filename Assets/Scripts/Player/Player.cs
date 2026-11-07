using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(FlashLight))]
public class Player : MonoBehaviour
{
    public InputReader input { get; private set; }
    public FlashLight flashLight { get; private set; };

    private Rigidbody2D rb;

    [Header("Settings")]
    [SerializeField] private float moveSpeed = 5f;

    private void Awake()
    {
        input = GetComponent<InputReader>();
        flashLight = GetComponent<FlashLight>();

        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Move();
    }

    #region Movement

    private void Move()
    {
        rb.linearVelocity = input.MoveValue * moveSpeed;
    }

    #endregion
}
