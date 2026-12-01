using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class HideObject : FurnitureObject
{
    [Header("Setting Type")]
    [SerializeField] private bool isCrouchUse = false; // for 
    //[SerializeField] private Transform outPosition;
    //[SerializeField] private float lerpSpeed = 0.1f;


    private Collider2D collider;
    private bool isPlayerUse = false;
    //private bool isPlayerInuse = false;

    [Header("Color Setting")]
    public Color alphaOnUse;
    private SpriteRenderer spriteRenderer;
    private bool isSetColor = false;


    //private bool isActive = false;


    private void Awake()
    {
        collider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    public override void Interact()
    {
        if (isOnArea)
        {
            Active(Player.Instance);
        }
        else if (isPlayerUse) 
        {
            Active(Player.Instance);
        }

    }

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
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAudio("OpenLocker");
            }

            Player.Instance.SetPlayerHide(true);
            Player.Instance.HidePlayer();
            isPlayerUse = true;
            Player.Instance.canMove = false;

            if (GetComponent<ShowLight>() != null)
            {
                GetComponent<ShowLight>().On();
            }
            
        }
        else 
        {
            Player.Instance.SetPlayerHide(false);
            Player.Instance.HidePlayer();
            isPlayerUse = false;
            Player.Instance.canMove = true;
            AudioManager.Instance.PlayAudio("CloseLocker");

            if (GetComponent<ShowLight>() != null)
            {
                GetComponent<ShowLight>().Off();
            }
        }

        //print(Player.Instance.GetPlayerHide());

    }


    #endregion

    #region isCrouchUse

    private void Update()
    {
        if (!isCrouchUse) return;

        bool isOverlapping = IsPlayerOverlapping();

        if (isOverlapping)
        {
            if (Player.Instance.isCrouch)
            {
                collider.isTrigger = true;

                if (!isPlayerUse)
                {
                    Player.Instance.SetPlayerHide(true);
                    Player.Instance.forceCrouch = true; 
                    isPlayerUse = true;
                    SetObjectAlpha(alphaOnUse.a);
                }
            }
        }

        else
        {
            if (isPlayerUse)
            {
                ExitCrouchHide(false);
            }

            if (!Player.Instance.isCrouch)
            {
                collider.isTrigger = false;
            }
        }
    }

    //private void OnTriggerStay2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        if (isCrouchUse)
    //        {
    //            if (Player.Instance.isCrouch)
    //            {
    //                Player.Instance.SetPlayerHide(true);
    //                isPlayerUse = true;

    //                if (!isSetColor) 
    //                {
    //                    isSetColor = true;
    //                    //Color spColor = spriteRenderer.color;
    //                    //spColor.a = alphaOnUse.a;
    //                    //spriteRenderer.color = spColor;

    //                    //print(spColor.a);
    //                }

    //            }
    //        }
    //    }
    //}


    //private void OnTriggerExit2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player") && isCrouchUse)
    //    {
    //        Player.Instance.SetPlayerHide(false);
    //        isPlayerUse = false;

    //        if (!Player.Instance.isCrouch)
    //        {
    //            collider.isTrigger = false;
    //            //block.SetActive(true);

    //            isSetColor = false;
    //            //Color spColor = spriteRenderer.color;
    //            //spColor.a = 1;
    //            //spriteRenderer.color = spColor;
    //            //print("exit");
    //        }
    //    }
    //}

    private void ExitCrouchHide(bool disableTrigger)
    {
        Player.Instance.SetPlayerHide(false);
        Player.Instance.forceCrouch = false; 
        isPlayerUse = false;
        SetObjectAlpha(1f);

        if (disableTrigger)
        {
            collider.isTrigger = false;
        }
    }

    private void SetObjectAlpha(float alpha)
    {
        print(alpha);
        if (spriteRenderer == null) return;
        Color spColor = spriteRenderer.color;
        spColor.a = alpha;
        spriteRenderer.color = spColor;
        isSetColor = (alpha < 1f);
    }

    private bool IsPlayerOverlapping()
    {
        if (Player.Instance == null || collider == null) return false;

        Collider2D[] playerColliders = Player.Instance.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in playerColliders)
        {
            
            if (!col.enabled) continue;

            
            if (collider.IsTouching(col))
            {
                return true;
            }
        }

        return false;
    }


    #endregion
}
