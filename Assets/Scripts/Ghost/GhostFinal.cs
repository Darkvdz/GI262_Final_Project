using UnityEditor.SceneManagement;
using UnityEngine;

public class GhostFinal : GhostBase
{
    [Header("Chase Settings")]
    public float attackRange = 1.5f;
    private float cooldownTimer = 0f;

    protected override void Start()
    {
        base.Start();
        stage = EnumGhostStage.Chasing; 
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
        if (playerTarget == null || isCooldown) return;

        float dist = Vector2.Distance(transform.position, playerTarget.position);
        if (dist <= attackRange)
        {
            Attack(playerTarget);
        }
    }

    protected override void Attack(Transform targetPlayer)
    {
        if (Player.Instance != null)
        {
            Player.Instance.TakeDamage(attackDamage);
        }

        isCooldown = true;
        cooldownTimer = attackCooldown;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
