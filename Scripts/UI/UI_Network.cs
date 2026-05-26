using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

// Host - Client 네트워크 연결용 UI
public class UI_Network : MonoBehaviour
{
    [SerializeField]
    Button hostBtn;

    [SerializeField]
    Button clientBtn;

    void Awake()
    {
        hostBtn.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartHost();
            gameObject.SetActive(false);
        });

        clientBtn.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartClient();
            gameObject.SetActive(false);
        });
    }
}
