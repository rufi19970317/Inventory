using UnityEngine;

public enum ItemType
{
    Default,
    Weapon
}

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public ItemType itemType; // 아이템 타입
    public GameObject original; // 원본 프리팹
    public GameObject equipGO; // 장착용 프리팹
    public int itemID; // 아이템 ID
    public string itemName; // 이름
    public string itemInfo; // UI 텍스트 표시용 정보
    public Sprite itemSprite; // 아이템 이미지
}
