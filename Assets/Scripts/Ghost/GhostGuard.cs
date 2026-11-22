using System.Collections;
using UnityEngine;

public class GhostGuard : GhostBase
{
    private Vector3 idlePosition;

    [Header("Ghost Guard Settings")]
    public float detectRadius = 5f;

    [Header("Hitbox Attacking")]
    public Transform hitPoint;
    public float attackRadius = 1.5f;

    protected override void Start()
    {
        base.Start();
        idlePosition = transform.position;

        stage = EnumGhostStage.Patrol;
        agent.SetDestination(idlePosition);
    }

    #region Behavior
    protected override void Behavior()
    {
        if (playerTarget == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);

        bool isHidden = Player.Instance.GetPlayerHide();

        if (distanceToPlayer <= attackRadius && !isHidden)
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

    #endregion

    #region Attacking

    protected override void Attack(Transform targetPlayer)
    {
        if (!isAttacking && !isCooldown)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        stage = EnumGhostStage.Attacking;
        agent.ResetPath();

        yield return new WaitForSeconds(attackDelay);

        if (playerTarget != null && Player.Instance != null)
        {
            Vector2 checkPosition = (hitPoint != null) ? hitPoint.position : transform.position;
            float distanceToPlayer = Vector2.Distance(checkPosition, playerTarget.position);

            if (distanceToPlayer <= attackRadius && !Player.Instance.GetPlayerHide())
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRadius);

        Gizmos.color = Color.red;
        Vector3 checkPos = (hitPoint != null) ? hitPoint.position : transform.position;
        Gizmos.DrawWireSphere(checkPos, attackRadius);
    }

    #endregion
}
