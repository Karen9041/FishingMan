using System;
using TMPro.EditorUtilities;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int _currentScore = 0;

    private void OnEnable()
    {
        EventManager.OnFishCaught += AddScore;
    }

    private void OnDisable()
    {
        EventManager.OnFishCaught -= AddScore;
    }

    private void AddScore(FishData data)
    {
        _currentScore += data.scoreValue;
        
        string scoreStr = UIUtils.GetScoreString(_currentScore);
        UIManager.Instance.UpdateScoreDisplay(scoreStr);
    }

}
