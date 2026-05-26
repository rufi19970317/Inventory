using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// 파괴 가능한 장애물
public class Obstacle : NetworkBehaviour
{
    [SerializeField]
    List<ItemData> dropItems = new List<ItemData>();
    ItemManager itemManager;

    NetworkVariable<int> hp = new NetworkVariable<int>(3);

    AudioSource audioSource;
    bool isDestroy = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        originalLocalPosition = transform.localPosition;
        itemManager = GameManager.Instance.GetItemManager();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            hp.Value = 3;

        isDestroy = false;
    }

    // 피격 시, 데미지
    [Rpc(SendTo.Server)]
    public void OnDamagedRpc()
    {
        if (isDestroy) return;

        hp.Value -= 1;

        if (hp.Value <= 0)
        {
            // 랜덤 아이템 소환
            if(dropItems.Count > 0)
                itemManager.DropItem(transform.position, dropItems[Random.Range(0, dropItems.Count)].itemID);

            isDestroy = true;
        }

        DamagedEffectRpc(isDestroy);
    }

    // 데미지 효과(흔들림) 재생
    [Rpc(SendTo.ClientsAndHost)]
    void DamagedEffectRpc(bool isDestroy)
    {
        this.isDestroy = isDestroy;

        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        audioSource.Play();
        shakeCoroutine = StartCoroutine(ShakeCoroutine());
    }

    // 흔들리는 애니메이션
    private float duration = 0.12f;
    private float strength = 0.08f;
    private float frequency = 30f;

    private Vector3 originalLocalPosition;
    private Coroutine shakeCoroutine;

    private IEnumerator ShakeCoroutine()
    {
        yield return new WaitForSeconds(0.1f);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float x = Mathf.Sin(elapsed * frequency) * strength;
            transform.localPosition = originalLocalPosition + new Vector3(x, 0f, 0f);

            yield return null;
        }

        transform.localPosition = originalLocalPosition;
        shakeCoroutine = null;

        if (IsServer && isDestroy)
        {
            if(IsSpawned) GetComponent<NetworkObject>().Despawn();
        }
    }
}
