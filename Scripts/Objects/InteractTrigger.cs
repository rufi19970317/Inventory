using UnityEngine;

public class InteractTrigger : MonoBehaviour
{
    Interactable interactable;

    void Start()
    {
        interactable = GetComponentInParent<Interactable>();
    }

    // 플레이어가 닿아있으면, 상호작용에 추가
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().AddInteractable(interactable);
        }
    }

    // 벗어나면, 반대로 적용
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().RemoveInteractable(interactable);
        }
    }
}
