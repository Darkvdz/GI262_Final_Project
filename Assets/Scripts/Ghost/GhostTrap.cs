using UnityEngine;

public class GhostTrap : GhostBase
{
    [Header("Ghost Trap Settings")]
    [SerializeField] private float trapRadius = 2f;
    [SerializeField] private float trapCooldown = 3f;

    private bool isTrapping = false;
    private float cooldownTimer = 0f;

    private Animator anim;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    protected override void Start()
    {
        base.Start();

        agent.speed = 0f;
    }

    protected override void Update()
    {
        base.Update();

        if (isCooldown)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                isCooldown = false;
            }
        }
    }

    protected override void Behavior()
    {
        if (isTrapping || isCooldown || playerTarget == null) return;

        if (Player.Instance.GetPlayerHide()) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

        if (distanceToPlayer <= trapRadius)
        {
            Attack(playerTarget);
        }
    }


    protected override void Attack(Transform targetPlayer)
    {
        if (anim != null) anim.SetBool("isCatching", true);

        isTrapping = true;

        if (EventTrap.Instance != null)
        {
            EventTrap.Instance.StartEvent(this);

            if (Player.Instance != null)
            {
                //print("Player is trapped by the ghost!");

                Rigidbody2D rb = Player.Instance.GetComponent<Rigidbody2D>();
                rb.linearVelocity = Vector2.zero;
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
            }
        }

    }

    public void PlayerEscaped()
    {

        if (anim != null) anim.SetBool("isCatching", false);

        isTrapping = false;
        isCooldown = true;
        cooldownTimer = trapCooldown;

        if (Player.Instance != null)
        {
            Rigidbody2D rb = Player.Instance.GetComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, trapRadius);
    }

}
