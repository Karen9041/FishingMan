using UnityEngine;

public class Fish : MonoBehaviour
{
    public FishData fishData; // Reference to the FishData ScriptableObject
    [SerializeField]

    private bool _isCaught = false;
    
    public void OnSpawn(FishData newData)
    {
        fishData = newData;
        _isCaught = false;
    }

    private void OnMouseDown()
    {
        if (_isCaught) return; // Prevent catching the fish multiple times

        if (!_isCaught)
        {
            _isCaught = true;

            // Trigger the event when the fish is caught
            EventManager.TriggerFishCaught(fishData);
            // Return the fish to the pool
            // Poolmanager.Instance.ReturnToPool(gameObject); 
            FindAnyObjectByType<FishPoolManager>().ReleaseFish(this.gameObject);
        }
    }
}

