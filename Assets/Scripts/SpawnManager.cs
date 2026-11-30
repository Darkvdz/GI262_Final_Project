using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;


[System.Serializable]
public struct ObstacleDic
{
    public int section;
    public List<GameObject> obstacleList;
}

[System.Serializable]
public struct StorageDic
{
    public int sectionLevel;
    public List<StorageObject> storageList;
}

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager instance;

    [Header("key data | !!! not insert anything in key")]
    [SerializeField] List<GameObject> KeyLists;
    private Queue<GameObject> Keys;


    [Header("level data |")]
    [SerializeField] private List<ObstacleDic> ObstacleData;

    [SerializeField] private List<StorageDic> StorageData;
    [SerializeField] private float ratio = 0.6f;
    [SerializeField] private float ratioHeal = 0.6f;

    private void Awake()
    {
        instance = this;
        Keys = new Queue<GameObject>(KeyLists);
    }

    private void Start()
    {
        SpawnItem();
        SpawnObstacle();
    }

    #region spawn Item
    public void SpawnItem() 
    {
        SpawnBattery();
        SpawnKey();
        SpawnHeal();
    }

    private void SpawnKey() 
    {
        int keyCount = KeyLists.Count;
        List<StorageDic> StorageDataDup = new List<StorageDic>(StorageData);
        int[] spawnSequence = new int[] { 1, 0, 3 };

        for (int i = 0; i < keyCount; i++)
        {
            if (StorageDataDup == null || StorageDataDup.Count == 0 || i+1 > StorageDataDup.Count)
            {
                return;
            }

            int maxRange = Mathf.Min(i + 1, StorageDataDup.Count);
            int sectionRandom = Random.Range(0, maxRange);
            var pair = StorageDataDup[i];

            List<StorageObject> storageInLevel = pair.storageList;
            int level = pair.sectionLevel;
            print(level);
            if (storageInLevel == null || storageInLevel.Count == 0)
            {
                return;
            }

            int randomIndex = Random.Range(0, storageInLevel.Count);
            StorageObject storage = storageInLevel[randomIndex];

            storage.haveKey = true;
            storage.keyNumber = spawnSequence[i];

            storageInLevel.RemoveAt(randomIndex);
        }
    }

    private void SpawnBattery() 
    {
        List<StorageObject> allStorage = ReturnTotalStorages();

        int batterySpawnCount = Mathf.RoundToInt(allStorage.Count * ratio);
        //print(batterySpawnCount);

        for (int i = 0; i < batterySpawnCount; i++) 
        {
            int sectionRandom = Random.Range(0, allStorage.Count);
            StorageObject storage = allStorage[sectionRandom];
            storage.haveBattery = true;

            allStorage.RemoveAt(sectionRandom);
        }
    }
    private void SpawnHeal() 
    {
        List<StorageObject> allStorage = ReturnTotalStorages();

        int healSpawnCount = Mathf.RoundToInt(allStorage.Count * ratioHeal);
        //print(batterySpawnCount);

        for (int i = 0; i < healSpawnCount; i++) 
        {
            int sectionRandom = Random.Range(0, allStorage.Count);
            StorageObject storage = allStorage[sectionRandom];
            storage.haveHeal = true;

            allStorage.RemoveAt(sectionRandom);
        }
    }

    private List<StorageObject> ReturnTotalStorages() 
    {
        List<StorageObject> allStorage = new List<StorageObject>();

        foreach (var pair in StorageData)
        {
            List<StorageObject> storageList = pair.storageList;
            foreach (StorageObject storage in storageList)
            {
                allStorage.Add(storage);
            }
        }

        return allStorage;


    }

    #endregion


    #region spawn Obstacle

    private void HideObstacle()
    {
        foreach (var pair in ObstacleData)
        {
            List<GameObject> obstacleList = pair.obstacleList;
            foreach(GameObject ob in obstacleList) 
            {
                ob.SetActive(false);
            }
        }
    }

    public void SpawnObstacle()
    {
        HideObstacle();
        //int count = ObstacleData.Count;

        foreach (var pair in ObstacleData) 
        {
            List<GameObject> obstacleList = pair.obstacleList;

            int randomObstacle = Random.Range(0, obstacleList.Count);

            GameObject obstacle = obstacleList[randomObstacle];
            obstacle.SetActive(true);
        }
    }

    #endregion

}
