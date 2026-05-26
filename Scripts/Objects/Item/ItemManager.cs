using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class ItemManager : NetworkBehaviour
{
    // 오브젝트 풀링 : 생성 제거 책임지는 풀링 만들기
    Pool pool;

    Inventory inventory;

    [SerializeField]
    UI_Inventory inventoryUI;

    // 아이템 프리팹 리스트
    [SerializeField]
    GameObject dropItemPrefab;
    [SerializeField]
    List<ItemData> itemDataList = new List<ItemData>();

    // 아이템 ID - 아이템 데이터 매핑
    public Dictionary<int, ItemData> itemDataDic { get; private set; } = new Dictionary<int, ItemData>();

    PlayerController player;
    public int selectedItemID { get; private set; }

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        Init();
    }

    // 초기화
    void Init()
    {
        pool = new Pool();

        for (int i = 0; i < itemDataList.Count; i++)
        {
            itemDataDic.Add(itemDataList[i].itemID, itemDataList[i]);
            pool.CreatePool(itemDataList[i].original, 10);
            pool.CreatePool(itemDataList[i].equipGO, 2);
        }
    }

    public void InitInventory()
    {
        inventory = GetComponent<Inventory>();

        inventoryUI.SetUI();

        // 인벤토리 UI 갱신
        for (int i = 0; i < inventory.items.Count; i++)
        {
            ItemData iData = inventory.items[i].itemID == -1 ? null : itemDataDic[inventory.items[i].itemID];
            inventoryUI.Refresh(i, iData, inventory.items[i].count, i == inventory.selected);
        }
        selectedItemID = -1;

        // 빠른 게임 확인을 위한 아이템 생성 (디버깅용)
        if(IsServer)
        {
            for (int i = 0; i < itemDataList.Count; i++)
            {
                Item item = Instantiate(dropItemPrefab).GetComponent<Item>();
                item.transform.position = transform.position + new Vector3(i, 0f, 0f);
                item.GetComponent<NetworkObject>().Spawn();
                item.SetItemRpc(itemDataList[i].itemID);
            }
        }
    }

    public void SetPlayer(PlayerController player)
    {
        this.player = player;
    }

    // 마우스 휠을 통한 선택 아이템 변경
    public void ChangeItemWheel(int n)
    {
        ChangeItem(inventory.selected + n);
    }

    // 아이템 변경
    public void ChangeItem(int num)
    {
        int nownum = num;

        if (nownum < 0) nownum = 4;
        else if (nownum >= 5) nownum = 0;

        inventory.SelectItem(nownum);

        UpdateInventoryUI();
        ChangePlayerEquipItem();
    }

    // 오브젝트 풀링 아이템 전달
    public GameObject PopPool(GameObject go)
    {
        return pool.Pop(go);
    }

    public void PushPool(GameObject go)
    {
        pool.Push(go);
    }

    // 인벤토리에 아이템 추가
    public void AddItemToInventory(Item item)
    {
        inventory.AddItemRpc(item.GetItemID());
    }

    // 오디오 재생용
    public void AddItemSuccess()
    {
        audioSource.Play();
    }

    // UI 및 장착 아이템 업데이트
    public void UpdateInventory(NetworkListEvent<ItemStruct> changeEvent)
    {
        ChangePlayerEquipItem();
        UpdateInventoryUI();
    }

    // UI 업데이트
    public void UpdateInventoryUI()
    {
        for (int i = 0; i < inventory.items.Count; i++)
        {
            ItemData iData = inventory.items[i].itemID == -1 ? null : itemDataDic[inventory.items[i].itemID];
            inventoryUI.Refresh(i, iData, inventory.items[i].count, i == inventory.selected);
        }
    }

    // 아이템 제출
    public void SubmitItem(int itemID)
    {
        inventory.RemoveItemServerRpc(itemID, false);
    }
    
    // 아이템 버리기 (플레이어)
    public void DropItem(Vector3 pos)
    {
        if (inventory.items[inventory.selected].itemID != -1)
        {
            inventory.RemoveItemServerRpc(inventory.items[inventory.selected].itemID, true);
        }
    }

    // 실제 아이템 드롭
    public void DropItem(Vector3 pos, int itemID)
    {
        if (itemDataDic[itemID] != null)
        {
            Item item = Instantiate(dropItemPrefab).GetComponent<Item>();
            item.transform.position = pos;
            item.GetComponent<NetworkObject>().Spawn();
            item.SetItemRpc(itemID);
        }
    }

    // 아이템 장착
    void ChangePlayerEquipItem()
    {
        if (selectedItemID == inventory.items[inventory.selected].itemID)
            return;

        selectedItemID = inventory.items[inventory.selected].itemID;
        ChangePlayerEquipItemRpc(player.GetComponent<NetworkObject>().OwnerClientId, selectedItemID);
    }

    [Rpc(SendTo.ClientsAndHost)]
    void ChangePlayerEquipItemRpc(ulong clientID, int nSelectedItemID)
    {
        GameManager.Instance.players[clientID].EquipItem(nSelectedItemID);
    }
}