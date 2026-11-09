using UnityEngine;

public class HideObject : FurnitureObject
{
    [Header("Setting Type")]
    [SerializeField] private bool isCrouchUse = false; // for 

    //private bool isActive = false;

    protected override void Active(Player player)
    {
        if (!isCrouchUse) 
        {
            HideEvent();
        }
    }



    #region Active

    private void HideEvent() 
    {

        if (!Player.Instance.GetPlayerHide())
        {
            // other code
            print("Hide");
            Player.Instance.SetPlayerHide(true);
        }
        else 
        {
            //other code
            print("Off");
            Player.Instance.SetPlayerHide(false);
        }

    }


    #endregion

    #region isCrouchUse

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);

        print("ss2");
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isCrouchUse)
            {
                Player.Instance.SetPlayerHide(true);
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
                Player.Instance.SetPlayerHide(false);
            }
        }

    }


    #endregion

}
