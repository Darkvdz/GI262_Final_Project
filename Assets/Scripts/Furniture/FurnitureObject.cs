using UnityEngine;

[RequireComponent(typeof(InputReader))]

public abstract class FurnitureObject : MonoBehaviour
{
    protected bool isLock = false;
    private bool isOnArea = false;

    private bool isInteract = false;

    public InputReader input { get; private set; }

    public virtual void Interact() 
    {
        if (isOnArea)
        {
            Active(Player.Instance); 
        }
    }

    protected virtual void Active(Player player) 
    {
    }


    #region OnTriger
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isOnArea = true;
        }
    }

    protected virtual void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isOnArea = false;
        }
    }


    #endregion

    #region OnInteractSetting

    private void OnEnable()
    {
        if (input != null)
        {
            input.InteractEvent += Interact;
        }
    }

    private void OnDisable()
    {
        if (input != null)
        {
            input.InteractEvent -= Interact;
        }
    }

    #endregion

}
