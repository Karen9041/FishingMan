using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

public class FishBookManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private FishItemUI itemPrefab;
    [SerializeField] private Transform contentParent;

    //Data Structure: Fish ID -> CaughtCount
    private Dictionary<int, int> _caughtFishDictionary = new Dictionary<int, int>();
    //UI tracking: Fish ID -> UI Item
    private Dictionary<int, FishItemUI> _activeUIItems = new Dictionary<int, FishItemUI>();

    // UI Object Pool
    private IObjectPool<FishItemUI> _uiPool;

    private void Awake()
    {
        _uiPool = new ObjectPool<FishItemUI>(
            createFunc: () => Instantiate(itemPrefab, contentParent),
            actionOnGet: (item) => item.gameObject.SetActive(true),
            actionOnRelease: (item) => item.gameObject.SetActive(false),
            actionOnDestroy: (item) => Destroy(item.gameObject),
            defaultCapacity: 5, maxSize: 20
        );
    }

    private void OnEnable()
    {
        // Å¥ ³¨³½¨Æ¥ó (Observer Pattern)
        EventManager.OnFishCaught += UpdateFishBook;
    }

    private void OnDisable()
    {
        EventManager.OnFishCaught -= UpdateFishBook;
    }

    private void UpdateFishBook(FishData data)
    {
        int fishID = data.fishID;

        // 1. Update internal data structure
        if (!_caughtFishDictionary.ContainsKey(fishID))
        {
            _caughtFishDictionary.Add(fishID, 1);
        }
        else
        {
            _caughtFishDictionary[fishID]++;
        }

        // 2. Update UI
        if (!_activeUIItems.ContainsKey(fishID))
        {
            // If it's the first time catching this fish, create a new UI item
            FishItemUI newItem = _uiPool.Get();
            newItem.SetData(data, _caughtFishDictionary[fishID]);
            _activeUIItems.Add(fishID, newItem);
        }
        else
        {
            // If the fish is already in the book, just update the count
            _activeUIItems[fishID].SetData(data, _caughtFishDictionary[fishID]);
        }
    }
}
