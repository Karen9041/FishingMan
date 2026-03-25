using UnityEngine;
using UnityEngine.Pool;

public class FishPoolManager : MonoBehaviour
{
    [SerializeField]
    private GameObject fishPrefab;
    private IObjectPool<GameObject> _fishPool;

    void Awake()
    {
        //init the pool with a maximum size of 20
        _fishPool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(fishPrefab),
            actionOnGet: fish => fish.SetActive(true),
            actionOnRelease: fish => fish.SetActive(false),
            actionOnDestroy: fish => Destroy(fish),
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: 20
        );
    }

    public GameObject GetFish()
    {
        return _fishPool.Get();
    }

    public void ReleaseFish(GameObject fish)
    {
        _fishPool.Release(fish);
    }
}
