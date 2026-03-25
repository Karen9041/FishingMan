using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    // Singleton instance
    public static UIManager Instance;

    [SerializeField]
    private TextMeshProUGUI _scoreText;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        { 
            Instance = this;
        }
    }
    public void UpdateScoreDisplay(string scoreStr)
    {
        _scoreText.text = $"Total Score: {scoreStr}";
    }

    //Loop Scroll
}

