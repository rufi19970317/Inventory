using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public abstract class UI_Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    protected Image icon;
    [SerializeField]
    protected TMP_Text countText;
    [SerializeField]
    protected GameObject selectedFrame;

    protected ItemData itemData = null;

    [SerializeField]
    UI_Description descUI;
    bool isPointerEnter = false;

    public abstract void Setup(ItemData item, int count, bool isSelected);

    // 슬롯에 마우스 올렸을 때, 아이템 설명 띄우기
    void Update()
    {
        if (isPointerEnter)
        {
            if (itemData == null && descUI.gameObject.activeSelf)
            {
                descUI.gameObject.SetActive(false);
            }
            else if(itemData != null)
            {
                if (!descUI.gameObject.activeSelf)
                    descUI.gameObject.SetActive(true);

                if (descUI.itemData != itemData)
                    descUI.Setup(itemData);
            }
        }
        else if(descUI.gameObject.activeSelf)
            descUI.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerEnter = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerEnter = false;
    }
}
