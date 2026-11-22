using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class HideObject : FurnitureObject
{
    [Header("Setting Type")]
    [SerializeField] private bool isCrouchUse = false; // for 
    [SerializeField] private Transform outPosition;
    [SerializeField] private float lerpSpeed = 0.1f;

    public GameObject block;


    private Collider2D collider;
    private bool isPlayerUse = false;
    private bool isPlayerInuse = false;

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
            Player.Instance.SetPlayerHide(true);
            Player.Instance.HidePlayer();
            isPlayerUse = true;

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


        if (Player.Instance.isCrouch)
        {
            //collider.isTrigger = true;
            block.SetActive(false);
            print(block.activeSelf);
        }
        else
        {

            if (isPlayerUse)
            {
                Player.Instance.gameObject.transform.position = outPosition.position;

                Player.Instance.SetPlayerHide(false);
                isPlayerUse = false;

                //collider.isTrigger = false;
                block.SetActive(true);
            }
            else if (!IsPlayerOverlapping())
            {
                //collider.isTrigger = false;
                block.SetActive(true);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isCrouchUse)
            {
                if (Player.Instance.isCrouch)
                {
                    Player.Instance.SetPlayerHide(true);
                    isPlayerUse = true;

                    if (!isSetColor) 
                    {
                        isSetColor = true;
                        Color spColor = spriteRenderer.color;
                        spColor.a = alphaOnUse.a;

                        print(spColor.a);
                    }

                }
            }
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && isCrouchUse)
        {
            Player.Instance.SetPlayerHide(false);
            isPlayerUse = false;

            if (!Player.Instance.isCrouch)
            {
                //collider.isTrigger = false;
                block.SetActive(true);

                isSetColor = false;
                Color spColor = spriteRenderer.color;
                spColor.a = 1;
                print("exit");
            }
        }
    }

    private bool IsPlayerOverlapping()
    {
        Collider2D playerCol = Player.Instance.GetComponent<Collider2D>();
        return playerCol != null && collider.IsTouching(playerCol);
    }


    #endregion

    #region Tranfrom Anim

    //private IEnumerator MoveOut() 
    //{
    //    while (Vector3.Distance(Player.Instance.gameObject.transform.position, outPosition.position) > 0.01f)
    //    {
    //        transform.position = Vector3.Lerp(Player.Instance.gameObject.transform.position, outPosition.position, lerpSpeed * Time.deltaTime);
    //        yield return null;
    //    }
    //}

    #endregion
}
