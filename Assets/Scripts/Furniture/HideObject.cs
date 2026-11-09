using UnityEngine;

public class HideObject : FurnitureObject
{
    [Header("Setting Type")]
    public bool isCrouchUse = false; // for 

    protected override void Active(Player player)
    {
        if (isCrouchUse)
        {

        }
        else 
        {
        
        }
    }


    #region isCrouchUse

    #endregion

}
