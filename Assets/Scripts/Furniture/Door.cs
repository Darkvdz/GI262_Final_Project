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
            Collider2D.enabled = false;

            if (!isSideDoor)
            {
                ChangeSprite();
            }
            else 
            {
                gameObject.SetActive(false);
            }

            // comment this after add pic

            //print(SpriteRenderer);

            //if (SpriteRenderer != null)
            //{
            //    Color color = SpriteRenderer.color;
            //    color.a = 0.25f;
            //    SpriteRenderer.color = color;
            //}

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
