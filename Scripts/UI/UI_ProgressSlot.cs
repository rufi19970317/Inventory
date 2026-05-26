using UnityEngine;

public class UI_ProgressSlot : UI_Slot
{
    // 목표 진행도 슬롯 세팅
    public override void Setup(ItemData item, int count, bool isComplete)
    {
        itemData = item;

        if (item == null)
        {
            // 아이템이 없는 경우
            gameObject.SetActive(false);
        }
        else
        {
            icon.sprite = item.itemSprite;
            icon.enabled = true;

            if (count == 0)
            {
                // 완료 표시
                countText.text = "Done";
                countText.color = Color.green;
            }
            else
            {
                countText.text = "x" + count.ToString();
                countText.color = Color.black;
            }
        }

        // 완료 시, 프레임
        selectedFrame.SetActive(isComplete);
    }
}
