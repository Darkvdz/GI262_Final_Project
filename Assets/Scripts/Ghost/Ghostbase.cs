using UnityEngine;
using UnityEngine.AI;

public enum EnumGhostStage
{
    Idle,
    Patrol,
    Chasing,
    Attacking
}

public abstract class GhostBase : MonoBehaviour
{
    [Header("Ghost Base Settings")]
    //public Transform target;
    protected Transform playerTarget;

    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;

    [Header("Ghost Base Attacking")]
    public float attackDamage = 10f;
    public float attackCooldown = 1f;
    public float attackDelay = 1f;
    protected bool isAttacking = false;
    protected bool isCooldown = false;


    protected EnumGhostStage stage;
    protected NavMeshAgent agent;


    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.speed = walkSpeed;

        stage = EnumGhostStage.Idle;

        if (Player.Instance != null)
        {
            playerTarget = Player.Instance.transform;
        }
        else
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTarget = playerObj.transform;
            }
        }

    }


    protected virtual void Update()
    {
        Movement(); 
        Behavior();
    }

    protected abstract void Behavior();
    protected abstract void Attack(Transform targetPlayer);

    private void Movement()
    {
        if (stage == EnumGhostStage.Idle || stage == EnumGhostStage.Attacking) return;

        if (stage == EnumGhostStage.Chasing)
        {
            if (playerTarget != null)
            {
                agent.speed = runSpeed;
                agent.SetDestination(playerTarget.position);
            }
        }

        else if (stage == EnumGhostStage.Patrol)
        {
            agent.speed = walkSpeed;
        }
    }
}
