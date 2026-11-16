using UnityEngine;

public class Door : FurnitureObject
{

    [SerializeField] private bool isLock = false;
    private Collider2D Collider2D;


    private void Awake()
    {
        Collider2D = GetComponent<Collider2D>();
    }

    protected override void Active(Player player)
    {
        if (!isLock) 
        {
            Collider2D.enabled = false;
            ChangeSprite();
        }
        else 
        {
            //
        }
    }

    #region lock menagement 
    public void unlockDoor() 
    {
        if (isLock) 
        {
            isLock = false;
        }
    }
    #endregion


}
