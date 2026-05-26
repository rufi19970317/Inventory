using TMPro;
using UnityEngine;

// 아이템 설명 UI
public class UI_Description : MonoBehaviour
{
    [SerializeField]
    TMP_Text itemName;

    [SerializeField]
    TMP_Text itemDesc;

    public ItemData itemData { get; private set; }

    public void Setup(ItemData item)
    {
        itemData = item;
        itemName.text = item.itemName;
        itemDesc.text = item.itemInfo;
    }
}
