using System.Collections;
using UnityEngine;

public class GhostGuard : GhostBase
{
    private Vector3 idlePosition;

    [Header("Ghost Guard Settings")]
    public float detectRadius = 5f;

    [Header("Hitbox Attacking")]
    public Transform hitPoint;
    public LayerMask playerLayer;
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
}
