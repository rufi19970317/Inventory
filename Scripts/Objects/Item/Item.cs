using Unity.Netcode;
using UnityEngine;

public class Item : NetworkBehaviour, Interactable
{
    [SerializeField]
    Transform cube;
    [SerializeField]
    GameObject pickUpUI;

    AudioSource audioSource;
    GameObject nowItem;

    NetworkVariable<int> itemID = new NetworkVariable<int>(-1);

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public override void OnNetworkSpawn()
    {
        isInteract = false;
        SetItem(itemID.Value);
    }

    public override void OnNetworkDespawn()
    {
        if (nowItem != null)
        {
            GameManager.Instance.GetItemManager().PushPool(nowItem);
            nowItem = null;
            GameManager.Instance.GetPlayer().RemoveInteractable(this);
        }
    }

    void OnEnable()
    {
        audioSource.Play();
    }

    void Update()
    {
        cube.Rotate(0f, 30f * Time.deltaTime, 0f);
    }

    // 세팅 및 초기화
    [Rpc(SendTo.ClientsAndHost)]
    public void SetItemRpc(int itemID)
    {
        if (IsServer) this.itemID.Value = itemID;

        SetItem(itemID);
    }

    void SetItem(int itemID)
    {
        if (nowItem != null) return;

        if (itemID == -1) return;

        ItemData itemData = GameManager.Instance.GetItemManager().itemDataDic[itemID];

        // 눈에 보이는 아이템 오브젝트 설정
        nowItem = GameManager.Instance.GetItemManager().PopPool(itemData.original);
        nowItem.transform.position = cube.position;
        nowItem.transform.rotation = Quaternion.Euler(-45f, 0f, -45f);
        nowItem.transform.localScale = cube.localScale;
        nowItem.transform.SetParent(cube);
        nowItem.SetActive(true);

        Clear();

        Debug.Log(itemID);
    }

    bool isInteract = false;
    // 인벤토리 추가 및 오브젝트 제거
    public bool Interact()
    {
        if (isInteract || !IsSpawned) return true;

        GameManager.Instance.GetItemManager().AddItemToInventory(this);
        isInteract = true;
        DespawnRpc();

        return true;
    }

    [Rpc(SendTo.Server)]
    public void DespawnRpc()
    {
        GetComponent<NetworkObject>().Despawn();
    }

    // 상호작용 UI
    public void OnInteract()
    {
        if(pickUpUI != null)
            pickUpUI.SetActive(true);
    }

    public void Clear()
    {
        if (pickUpUI != null)
            pickUpUI.SetActive(false);
    }

    public int GetItemID()
    {
        return itemID.Value;
    }
}
