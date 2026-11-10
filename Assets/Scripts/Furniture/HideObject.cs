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


    private Collider2D collider;
    private bool isPlayerUse = false;
    private bool isPlayerInuse = false;



    //private bool isActive = false;


    private void Awake()
    {
        collider = GetComponent<Collider2D>();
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
        if (isCrouchUse) 
        {
            if (Player.Instance.isCrouch)
            {
                collider.isTrigger = true;
            }
            else 
            {
                if (isPlayerUse)
                {
                    Player.Instance.gameObject.transform.position = outPosition.position;
                    isPlayerUse = false;
                    collider.isTrigger = false;
                    //StartCoroutine(MoveOut());
                }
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
                }
            }
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isCrouchUse)
            {
                Player.Instance.SetPlayerHide(false);
                isPlayerUse = false;
            }
        }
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
