using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(InputReader))]

public abstract class FurnitureObject : MonoBehaviour
{
    protected bool isLock = false;
    private bool isOnArea = false;

    private bool isInteract = false;

    public Player player { get; private set; }




    #region OnInteractSetting
    private void Awake()
    {
        player = Player.Instance;
    }
    private void OnEnable()
    {
        
         player.input.InteractEvent += Interact;

    }

    private void OnDisable()
    {
        
         player.input.InteractEvent -= Interact;
        
    }

    #endregion

    public virtual void Interact() 
    {
        print("checkkk");

        if (isOnArea)
        {
            print("work");
            Active(Player.Instance); 
        }
    }

    protected virtual void Active(Player player) 
    {
    }


    #region OnTriger
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        print("ss");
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

    

}
