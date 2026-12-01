using UnityEngine;

public class Door : FurnitureObject
{

    //[SerializeField] private bool isLock = false;
    private Collider2D Collider2D;

    public bool isSideDoor = false;


    private void Awake()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
        off = SpriteRenderer.sprite;

        Collider2D = GetComponent<Collider2D>();
    }

    protected override void Active(Player player)
    {
        if (!isLock)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAudio("ชื่อเสียงเปิดประตู");
            }

            Collider2D.enabled = false;

            if (!isSideDoor)
            {
                ChangeSprite();
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
        else
        {
    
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
