using UnityEngine;

// 상호작용 가능 오브젝트
public interface Interactable
{
    public void OnInteract();
    public bool Interact();
    public void Clear();
}
