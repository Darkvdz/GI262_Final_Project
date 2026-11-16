using UnityEngine;

public class CheckPoint : FurnitureObject
{
    [Header("Check Point")]
    [SerializeField] private Transform checkPoint;
    protected override void Active(Player player)
    {
        GameManager.Instance.SaveCheckPoint(checkPoint);
    }
}
