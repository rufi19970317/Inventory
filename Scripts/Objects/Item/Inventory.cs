using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public struct ItemStruct : INetworkSerializable, IEquatable<ItemStruct>
{
    public int itemID; // 종류
    public int count; // 개수

    public bool Equals(ItemStruct other)
    {
        return itemID == other.itemID && count == other.count;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref itemID);
        serializer.SerializeValue(ref count);
    }
}

public class Inventory : NetworkBehaviour
{
    // 5칸 슬롯 : 순서 =  0 ~ 4, 저장 = 아이템 종류 + 개수
    public NetworkList<ItemStruct> items = new NetworkList<ItemStruct>();
    Dictionary<int, int> itemsP = new Dictionary<int, int>(); // 아이템 인벤토리 위치 : ItemID - pos
    ItemManager itemManager;

    public int selected { get; private set; } = 0;

    public override void OnNetworkSpawn()
    {
        itemManager = GetComponent<ItemManager>();

        if (IsServer)
        {
            for (int i = 0; i < 5; i++)
            {
                items.Add(new ItemStruct { itemID = -1, count = 0 });
            }
        }

        items.OnListChanged += itemManager.UpdateInventory;

        itemManager.InitInventory();
    }

    // 아이템 추가
    [Rpc(SendTo.Server)]
    public void AddItemRpc(int nItemID, RpcParams rpcParams = default)
    {
        // 이미 있으면, 개수 + 1
        if(itemsP.ContainsKey(nItemID))
        {
            items[itemsP[nItemID]] = new ItemStruct
            {
                itemID = items[itemsP[nItemID]].itemID,
                count = items[itemsP[nItemID]].count + 1
            }; 
            AddItemClientRpc();
        }
        // 없으면 추가
        else
        {
            // 빈칸 순차 탐색
            for(int i = 0; i < 5; i++)
            {
                // 빈칸이면 넣기
                if (items[i].itemID == -1)
                {
                    itemsP.Add(nItemID, i);

                    items[i] = new ItemStruct
                    {
                        itemID = nItemID,
                        count = 1
                    };
                    AddItemClientRpc();
                    return;
                }
            }

            // 빈칸 없으면 실패 : 플레이어 위치에 떨어뜨리기
            DropItemToSenderPlayer(nItemID, rpcParams.Receive.SenderClientId);
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void AddItemClientRpc()
    {
        itemManager.AddItemSuccess();
    }


    // 아이템 제거 (1개)
    [Rpc(SendTo.Server)]
    public void RemoveItemServerRpc(int nitemID, bool isDrop, RpcParams rpcParams = default)
    {
        // 있으면 제거
        if (!itemsP.ContainsKey(nitemID))
            return;

        int nPos = itemsP[nitemID];

        if (items[nPos].itemID != -1)
        {
            int nID = items[nPos].itemID;
            int nCount = items[nPos].count - 1;

            // 아이템 버리기
            if (isDrop)
                DropItemToSenderPlayer(nID, rpcParams.Receive.SenderClientId);

            // 개수가 0이면, 완전히 제거
            if (nCount <= 0)
            {
                itemsP.Remove(nID);
                nID = -1;
            }

            items[nPos] = new ItemStruct
            {
                itemID = nID,
                count = nCount            
            };

        }
    }

    // 아이템 반환
    void DropItemToSenderPlayer(int itemID, ulong senderClientId)
    {
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderClientId, out var client))
            return;

        if (client.PlayerObject == null)
            return;

        itemManager.DropItem(client.PlayerObject.transform.position, itemID);
    }

    // 아이템 선택
    public void SelectItem(int index)
    {
        if (index < 0 || index >= 5)
            return;

        selected = index;
    }
}
