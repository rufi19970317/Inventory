using UnityEngine;

public class CameraController : MonoBehaviour
{
    // 플레이어를 따라다니는 카메라
    [SerializeField]
    float cameraDepth = 8f; // 카메라 depth

    Transform player;

    public void Init(PlayerController player)
    {
        this.player = player.transform;
    }

    void LateUpdate()
    {
        if(player != null)
            transform.position = new Vector3(player.position.x, transform.position.y, player.position.z - cameraDepth);
    }
}
