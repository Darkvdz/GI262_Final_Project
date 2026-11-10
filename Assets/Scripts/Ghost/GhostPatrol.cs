using UnityEngine;
using UnityEngine.AI;

public class GhostPatrol : GhostBase
{
    [Header("Ghost Patrol Settings")]
    public float patrolRadius = 5f;
    public float waitDuration = 2f;
    public float detectRadius = 7f;

    public float attackRadius = 1.5f;

    private float waitTimer = 0f;
    private bool isWaiting = false;



    protected virtual void Start()
    {
        base.Start();

        stage = EnumGhostStage.Patrol;
    }

    protected virtual void Update()
    {
        base.Update();
    }


    #region Behavior
    protected override void Behavior()
    {
        #region stage Chasing

        if (playerTarget != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);

            if (distanceToPlayer <= attackRadius)
            {
                agent.ResetPath();
                Attack(playerTarget);
            }
            else if (distanceToPlayer <= detectRadius)
            {
                stage = EnumGhostStage.Chasing;
                // print(stage);
            }
            else if (distanceToPlayer > detectRadius && stage == EnumGhostStage.Chasing)
            {
                stage = EnumGhostStage.Patrol;
                isWaiting = false;
                RamdomDestination();
            }
        }

        #endregion

        #region stage Patrol

        if (stage != EnumGhostStage.Patrol) return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (!isWaiting)
            {
                isWaiting = true;
                waitTimer = 0f;
            }
            else
            {
                waitTimer += Time.deltaTime;
                if (waitTimer > waitDuration)
                {
                    isWaiting = false;
                    RamdomDestination();
                }
            }
        }

        #endregion
    }


    protected override void Attack(Transform targetPlayer)
    {
        print("Ghost Patrol is attacking the player!");
    }

    #endregion


    #region Random Destination

    private void RamdomDestination()
    {
        Vector2 randomDir2D = Random.insideUnitCircle * patrolRadius;

        Vector3 randomPoint = transform.position + new Vector3(randomDir2D.x, randomDir2D.y, 0f);

        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomPoint, out hit, patrolRadius, 1))
        {
            agent.SetDestination(hit.position);
        }
        else
        {
            RamdomDestination();
        }
    }

    #endregion

}
