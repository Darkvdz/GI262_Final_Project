using UnityEngine;
using UnityEngine.AI;

public enum EnumGhostStage
{
    Idle,
    Patrol,
    Chasing
}

public abstract class GhostBase : MonoBehaviour
{
    [Header("Ghost Base Settings")]
    //public Transform target;
    public Transform playerTarget;

    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;

    protected EnumGhostStage stage;
    protected NavMeshAgent agent;

    private bool isHiding = false;


    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.speed = walkSpeed;

        stage = EnumGhostStage.Idle;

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
        if (stage == EnumGhostStage.Idle) return;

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
