using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishItemUI : MonoBehaviour
{
    [SerializeField] private Image fishIcon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI countText;

    public void SetData(FishData data, int count)
    {
        fishIcon.sprite = data.fishSprite;
        nameText.text = data.fishName;
        countText.text = $"x{count}";
    }
}
