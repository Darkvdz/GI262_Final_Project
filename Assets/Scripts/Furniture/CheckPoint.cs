using UnityEngine;

public class CheckPoint : FurnitureObject
{
    protected override void Active(Player player)
    {
        GameManager.Instance.SaveCheckPoint(gameObject.transform);
    }
}
