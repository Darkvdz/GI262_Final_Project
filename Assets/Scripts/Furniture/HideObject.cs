using UnityEngine;

public class HideObject : FurnitureObject
{
    [Header("Setting Type")]
    public bool isCrouchUse = false; // for 

    protected override void Active(Player player)
    {
        
    }


    #region isCrouchUse

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);


        if (collision.gameObject.CompareTag("Player"))
        {
            if (isCrouchUse)
            {

            }
        }

    }

    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);

        if (collision.gameObject.CompareTag("Player"))
        {
            if (isCrouchUse)
            {

            }
        }

    }


    #endregion

}
