using UnityEngine;

public class AttackTrigger : MonoBehaviour
{
    // 간단한 공격 구현
    PlayerController playerController;

    void OnEnable()
    {
        playerController = GetComponentInParent<PlayerController>();
    }

    void OnDisable()
    {
        playerController = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playerController == null) return;

        if(other.CompareTag("Obstacle"))
        {
            // 공격 범위에 닿은 오브젝트를 추가하는 방식
            playerController.AttackObstacle(other.GetComponent<Obstacle>());
        }
    }
}