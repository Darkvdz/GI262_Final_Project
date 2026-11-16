using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GhostPatrol : GhostBase
{
    [Header("Ghost Patrol Settings")]
    public float patrolRadius = 5f;
    public float waitDuration = 2f;
    public float detectRadius = 7f;

    [Header("Hitbox Attacking")]
    public Transform hitPoint;
    public LayerMask playerLayer;
    public float attackRadius = 1.5f;

    private float waitTimer = 0f;
    private bool isWaiting = false;

    protected override void Start()
    {
        base.Start();

        stage = EnumGhostStage.Patrol;
    }

    protected override void Update()
    {
        base.Update();
    }


    #region Behavior
    protected override void Behavior()
    {
        if (stage == EnumGhostStage.Attacking) return;  

        #region stage Chasing

        if (playerTarget != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);

            bool isHidden = Player.Instance.GetPlayerHide();

            if (distanceToPlayer <= attackRadius)
            {
                Attack(playerTarget);
            }
            else if (distanceToPlayer <= detectRadius)
            {
                stage = EnumGhostStage.Chasing;
                // print(stage);
            }
            else if ((distanceToPlayer > detectRadius || isHidden) && stage == EnumGhostStage.Chasing)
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
        if (!isAttacking && !isCooldown)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    #endregion

    #region Attack Routine

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        stage = EnumGhostStage.Attacking;
        agent.ResetPath();

        yield return new WaitForSeconds(attackDelay);

        Vector2 checkPosition;
        if (hitPoint != null) checkPosition = hitPoint.position;
        else checkPosition = transform.position;

        Collider2D hitPlayer = Physics2D.OverlapCircle(checkPosition, attackRadius, playerLayer);

        if (hitPlayer != null && hitPlayer.CompareTag("Player"))
        {
            if (Player.Instance != null)
            {
                Player.Instance.TakeDamage(attackDamage);
            }
        }

        isAttacking = false;
        isCooldown = true;
        stage = EnumGhostStage.Idle;

        yield return new WaitForSeconds(attackCooldown);
        isCooldown = false;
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
