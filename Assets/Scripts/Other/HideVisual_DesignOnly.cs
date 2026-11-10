using UnityEngine;

public class HideVisual_DesignOnly : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool isHideOnlySprite = false;

    void Start()
    {
        if (isHideOnlySprite)
        {
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

}
