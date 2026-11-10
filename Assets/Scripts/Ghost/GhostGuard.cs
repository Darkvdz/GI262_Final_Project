using UnityEngine;

public class GhostGuard : GhostBase
{
    private Vector3 idlePosition;

    [Header("Ghost Guard Settings")]
    public float detectRadius = 5f;
    public float attackRadius = 1.5f;

    protected override void Start()
    {
        base.Start();
        idlePosition = transform.position;

        stage = EnumGhostStage.Patrol;
        agent.SetDestination(idlePosition);
    }

    protected override void Update()
    {
        base.Update(); 
    }

    protected override void Behavior()
    {
        if (playerTarget == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);

        if (distanceToPlayer <= attackRadius)
        {
            agent.ResetPath();
            Attack(playerTarget);
        }

        else if (distanceToPlayer <= detectRadius)
        {
            stage = EnumGhostStage.Chasing; 
        }

        else
        {
            float distanceToIdlePoint = Vector2.Distance(transform.position, idlePosition);

            if (distanceToIdlePoint > agent.stoppingDistance)
            {
                stage = EnumGhostStage.Patrol;
                agent.SetDestination(idlePosition); 
            }
            else
            {
                stage = EnumGhostStage.Idle;
            }
        }
    }

    protected override void Attack(Transform targetPlayer)
    {
        print("Ghost Guard is attacking the player!");
    }
}
