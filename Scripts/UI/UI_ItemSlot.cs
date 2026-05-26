using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI_ItemSlot : UI_Slot
{
    // 인벤토리용 슬롯 세팅
    public override void Setup(ItemData item, int count, bool isSelected)
    {
        itemData = item;

        if (item == null)
        {
            // 아이템이 없는 경우
            icon.sprite = null;
            icon.enabled = false;
            countText.text = "";
        }
        else
        {
            // 아이템이 있는 경우
            icon.sprite = item.itemSprite;
            icon.enabled = true;
            countText.text = "x" + count.ToString();
        }

        // 현재 선택 중인 아이템 표시
        selectedFrame.SetActive(isSelected);
    }
}
