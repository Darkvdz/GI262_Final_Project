using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(InputReader))]

public abstract class FurnitureObject : MonoBehaviour
{
    [SerializeField] protected bool isLock = false;
    protected bool isOnArea = false;

    [Header("Sprite Setting")]
    [SerializeField] protected Sprite on = null;
    [SerializeField] protected Sprite off = null;
    public bool isSwapSpriteAble = false;
    protected SpriteRenderer SpriteRenderer;

    private void Awake()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
        off = SpriteRenderer.sprite;
    }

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


    #region Change Sprite

    protected void ChangeSprite() 
    {
        
        if (on != null) 
        {
            SpriteRenderer.sprite = on;
            print("work");
        }
        else if (off != null && isSwapSpriteAble) 
        {
            SpriteRenderer.sprite = off;
        }
    }


    #endregion


}
