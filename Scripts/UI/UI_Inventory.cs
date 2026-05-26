using System.Collections.Generic;
using UnityEngine;

public class UI_Inventory : MonoBehaviour
{
    // 현재 인벤토리 상태 UI
    [SerializeField]
    GameObject uiSlotPrefab;

    UI_Slot[] slotUIs = new UI_Slot[5];

    // 초기화
    public void SetUI()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            slotUIs[i] = Instantiate(uiSlotPrefab, transform).GetComponent<UI_Slot>();
        }
    }

    // 새로고침
    public void Refresh(int num, ItemData itemData, int count, bool selected)
    {
        slotUIs[num].Setup(itemData, count, selected);
    }
}
