using UnityEngine;
using UnityEngine.Audio;

// 클리어 시, 포탈 : 클리어 UI와 연결
public class ClearPortal : MonoBehaviour, Interactable
{
    [SerializeField]
    GameObject interactUI;

    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // 상호작용
    public bool Interact()
    {
        if(GameManager.Instance.isClear)
        {
            audioSource.Play();
            GameManager.Instance.Clear(); // 클리어 UI
            return true;
        }
        return false;
    }

    // 상호작용 UI
    public void OnInteract()
    {
        interactUI.SetActive(true);
    }

    public void Clear()
    {
        interactUI.SetActive(false);
    }
}
