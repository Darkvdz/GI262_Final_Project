using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(InputReader))]

public abstract class FurnitureObject : MonoBehaviour
{
    protected bool isLock = false;
    protected bool isOnArea = false;

    private bool isInteract = false;

    #region OnInteractSetting

    private void OnEnable()
    {
        Player.Instance.input.InteractEvent += Interact;
    }

    private void OnDisable()
    {
        Player.Instance.input.InteractEvent -= Interact;
    }

    #endregion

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

    public void CallOnInteract(bool onOff) 
    {
        isOnArea = onOff;
    }


    #endregion

    

}
