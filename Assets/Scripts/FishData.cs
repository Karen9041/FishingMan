using UnityEngine;

[CreateAssetMenu(fileName = "FishData", menuName = "Scriptable Objects/FishData")]
public class FishData : ScriptableObject
{
    [Header("Fish Information")]
    public int fishID;
    public string fishName;
    [TextArea(2,5)]
    public string fishDescription;
    public Sprite fishSprite;

    [Header("Fish Attributes")]
    public int scoreValue;
    public float speed;

    [Header("Fish Prefab")]
    public GameObject fishPrefab;
}
