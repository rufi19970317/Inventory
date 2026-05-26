using System.Collections.Generic;
using UnityEngine;

public enum PlayerAnimState
{
    Idle,
    Walk,
    Run,
    Attack,
    Punch,
}

// 간단한 플레이어 애니메이터
public class PlayerAnimator : MonoBehaviour
{
    // 오디오 클립
    // 0 = Walk, 1 = Run, 2 = Attack, 3 = Punch
    [SerializeField]
    List<AudioClip> clips = new List<AudioClip>();

    AudioSource audioSource;

    Animator anim;
    PlayerAnimState animState = PlayerAnimState.Idle;

    // 트리거 후, 오디오 재생
    public PlayerAnimState PlayerState
    {
        get { return animState; }
        private set
        {
            if (animState == value) return;

            animState = value;
            switch(animState)
            {
                case PlayerAnimState.Idle:
                    anim.SetTrigger("Idle");
                    audioSource.clip = null;
                    audioSource.Stop();
                    break;
                case PlayerAnimState.Walk:
                    anim.SetTrigger("Walk");
                    audioSource.clip = clips[0];
                    audioSource.loop = true;
                    audioSource.Play();
                    break;
                case PlayerAnimState.Run:
                    anim.SetTrigger("Run");
                    audioSource.clip = clips[1];
                    audioSource.loop = true;
                    audioSource.Play();
                    break;
                case PlayerAnimState.Attack:
                    anim.SetTrigger("Attack");
                    audioSource.clip = clips[2];
                    audioSource.loop = false;
                    audioSource.Play();
                    break;
                case PlayerAnimState.Punch:
                    anim.SetTrigger("Punch");
                    audioSource.clip = clips[3];
                    audioSource.loop = false;
                    audioSource.Play();
                    break;

            }
        }
    }

    void Awake()
    {
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    public void SetAnimation(PlayerAnimState playerState)
    {
        PlayerState = playerState;
    }

    void Update()
    {
        // 공격 애니메이션 후, Idle로 수동 변환
        if(PlayerState == PlayerAnimState.Attack || PlayerState == PlayerAnimState.Punch)
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

            if ((stateInfo.IsName("Attack") || stateInfo.IsName("Punch")) && stateInfo.normalizedTime >= 1f)
                PlayerState = PlayerAnimState.Idle;
        }
    }
}
