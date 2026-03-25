using System;
using UnityEngine;

public static class EventManager
{
    // Event triggered when a fish is caught, passing the FishData as an argument
    public static Action<FishData> OnFishCaught;

    public static void TriggerFishCaught(FishData fishData)
    {
        OnFishCaught?.Invoke(fishData);
    }
}
