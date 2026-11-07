using UnityEngine;
using UnityEngine.AI;

public abstract class Ghostbase : MonoBehaviour
{
    [Header("Ghost Base Settings")]
    public Transform target;
    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;

    protected NavMeshAgent agent;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;

        agent.speed = walkSpeed;


    }

    // Update is called once per frame
    protected virtual void Update()
    {
        Movement(); 
        Behavior();
    }

    protected abstract void Behavior();
    protected abstract void Attack(Transform targetPlayer);

    private void Movement()
    {
        if (target != null)
        {
            agent.SetDestination(target.position);
        }
    }
}
