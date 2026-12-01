using UnityEngine;

public class StorageObject : FurnitureObject
{
    public bool haveKey = false;
    public int keyNumber = 0;

    public bool haveBattery = false;

    public bool haveHeal = false;
    
    private bool isOpen = false;

    protected override void Active(Player player)
    {
        if (!isOpen)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAudio("OpenDesk");
            }

            UIManager.Instance.StorageUI.SetActive(true);
            GameManager.Instance.currentStorage = this;
            spawnItem();
            isOpen = true;
            Player.Instance.canMove = false;

            ChangeSprite();

        }
        else
        {
            GameManager.Instance.currentStorage = null;
            despawnItem();
            UIManager.Instance.StorageUI.SetActive(false);
            isOpen = false;
            Player.Instance.canMove = true;
            AudioManager.Instance.PlayAudio("CloseDesk");
        }
    }

    #region Item Visual

    private void spawnItem() 
    {
        if (haveKey) 
        {
            switch (keyNumber) 
            {
                case 0:
                    UIManager.Instance.Paper_UI.SetActive(true);
                    break;
                case 1:
                    UIManager.Instance.Key1_UI.SetActive(true);
                    break;
                case 2:
                    UIManager.Instance.Key2_UI.SetActive(true);
                    break;
                case 3:
                    UIManager.Instance.Key3_UI.SetActive(true);
                    break;
                
            }
        }

        if (haveBattery) 
        {
            UIManager.Instance.Battery_UI.SetActive(true);
        }

        if (haveHeal) 
        {
            UIManager.Instance.Battery_UI.SetActive(true);
        }

    }


    private void despawnItem()
    {
        UIManager.Instance.Battery_UI.SetActive(false);
        UIManager.Instance.Key1_UI.SetActive(false);
        UIManager.Instance.Key2_UI.SetActive(false);
        UIManager.Instance.Key3_UI.SetActive(false);
    }
    #endregion



}
