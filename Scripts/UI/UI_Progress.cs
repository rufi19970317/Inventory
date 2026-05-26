using System.Collections.Generic;
using UnityEngine;

public class UI_Progress : MonoBehaviour
{
    // 목표 진행도 UI
    [SerializeField]
    Transform grid;
    [SerializeField]
    GameObject clearUI;
    [SerializeField]
    GameObject uiSlotPrefab;

    UI_Slot[] slotUIs = new UI_Slot[3];

    // 초기화
    public void SetUI()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            slotUIs[i] = Instantiate(uiSlotPrefab, grid).GetComponent<UI_Slot>();
        }
    }

    // 새로고침
    public void Refresh(int num, ItemData itemData, int count)
    {
        slotUIs[num].Setup(itemData, count, count == 0);
    }

    // 클리어 표시
    public void OnClearUI()
    {
        clearUI.SetActive(true);
    }
}
