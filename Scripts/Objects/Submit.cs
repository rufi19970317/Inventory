using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Audio;

// 목표 오브젝트 제출
public class Submit : NetworkBehaviour, Interactable
{
    ItemManager itemManager;

    [SerializeField]
    UI_Progress progressUI;
    [SerializeField]
    GameObject submitUI;

    [SerializeField]
    List<ItemData> requireItemList = new List<ItemData>();

    NetworkList<ItemStruct> requireItems = new NetworkList<ItemStruct>();

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        itemManager = GameManager.Instance.GetItemManager();
    }

    public override void OnNetworkSpawn()
    {
        Init();
    }

    // 초기화
    public void Init()
    {
        progressUI.SetUI();

        if(IsServer)
        {
            for (int i = 0; i < 3; i++)
            {
                requireItems.Add(new ItemStruct
                {
                    itemID = requireItemList[i].itemID,
                    count = 1
                });
            }
        }
        requireItems.OnListChanged += UpdateProgressUI;
        UpdateProgressUI();
    }

    // UI 업데이트
    void UpdateProgressUI(NetworkListEvent<ItemStruct> changeEvent = default)
    {
        bool isClear = true;
        for(int i = 0; i < requireItems.Count; i++)
        {
            progressUI.Refresh(i, itemManager.itemDataDic[requireItems[i].itemID], requireItems[i].count);

            if (requireItems[i].count > 0)
                isClear = false;
        }

        // 클리어 시
        if (isClear) progressUI.OnClearUI();

        GameManager.Instance.SetClear(isClear);
    }

    // 상호작용
    public bool Interact()
    {
        InteractRpc(itemManager.selectedItemID);
        return false;
    }

    // 아이템 제출
    [Rpc(SendTo.Server)]
    void InteractRpc(int itemID)
    {
        if (itemID != -1)
        {
            for (int i = 0; i < requireItems.Count; i++)
            {
                // 아이템이 일치하는지
                if (requireItems[i].itemID == itemID)
                {
                    // 목표 개수 달성 확인
                    if (requireItems[i].count >= 1)
                    {
                        // 아이템 제출
                        InteractClientRpc();
                        requireItems[i] = new ItemStruct { itemID = requireItems[i].itemID, count = requireItems[i].count - 1  };
                        itemManager.SubmitItem(itemID);
                    }
                    return;
                }
            }
        }
    }

    // 오디오 재생용
    [Rpc(SendTo.ClientsAndHost)]
    void InteractClientRpc()
    {
        audioSource.Play();
    }

    // 상호작용 UI
    public void OnInteract()
    {
        submitUI.SetActive(true);
    }

    public void Clear()
    {
        submitUI.SetActive(false);
    }
}
