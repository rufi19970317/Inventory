using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Unity.Netcode;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PlayerController : NetworkBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] Transform weaponPos;

    private Rigidbody rb;
    private PlayerAnimator anim;
    private Vector2 moveInput;
    private bool isRunning;
    private bool equipWeapon;
    ItemManager itemManager;

    // 들고 있는 아이템
    NetworkVariable<int> equipItemID = new NetworkVariable<int>(-1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    GameObject nowEquip;

    // 키 입력 : Owner 일 때만, 켜기
    PlayerInput m_PlayerInput; 

    private void Awake()
    {
        m_PlayerInput = GetComponent<PlayerInput>();
        m_PlayerInput.enabled = false;

        rb = GetComponent<Rigidbody>();
        anim = GetComponent<PlayerAnimator>();
    }

    public override void OnNetworkSpawn()
    {
        m_PlayerInput.enabled = IsOwner;
        Init();
        if (IsOwner)
        {
            GameManager.Instance.GetCameraController().Init(this);
            GameManager.Instance.PlayerInitComplete(this);
        }
        GameManager.Instance.AddPlayer(OwnerClientId, this);
        EquipItem(equipItemID.Value);
    }

    public override void OnNetworkDespawn()
    {
        m_PlayerInput.enabled = false;
    }

    public void Init()
    {
        itemManager = GameManager.Instance.GetItemManager();
        equipWeapon = false;
    }

    void Update()
    {
        if (!IsOwner) return;

        UpdateAnimation();
    }

    // Move 애니메이션 설정 : 움직이는 경우에만 변경
    void UpdateAnimation()
    {
        // 공격 중에는 변경 x
        if(anim.PlayerState == PlayerAnimState.Attack || anim.PlayerState == PlayerAnimState.Punch)
            return;

        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;

        bool isMoving = horizontalVelocity.sqrMagnitude > 0.01f;

        if(isMoving)
        {
            anim.SetAnimation(isRunning ? PlayerAnimState.Run : PlayerAnimState.Walk);
        }
        else
        {
            anim.SetAnimation(PlayerAnimState.Idle);
        }
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;

        Move();
        Rotate();
    }

    // 아이템 장착
    public void EquipItem(int itemID)
    {
        // 현재 장비 반납
        if(nowEquip != null)
        {
            itemManager.PushPool(nowEquip);
        }

        // 없으면 return
        if (itemID == -1)
        {
            if(IsOwner) equipItemID.Value = -1;
            nowEquip = null;
            equipWeapon = false;
            return;
        }

        if (IsOwner) equipItemID.Value = itemID;

        GameObject equip = itemManager.PopPool(itemManager.itemDataDic[itemID].equipGO);
        equipWeapon = (itemManager.itemDataDic[itemID].itemType == ItemType.Weapon);

        nowEquip = equip;
        nowEquip.transform.SetParent(weaponPos);
        nowEquip.transform.position = weaponPos.position;
        nowEquip.transform.localRotation = Quaternion.Euler(180f, 0f, 90f);
        nowEquip.SetActive(true);
    }

    // 실제 공격
    HashSet<Obstacle> attackObs = new HashSet<Obstacle>();
    public void AttackObstacle(Obstacle obs)
    {
        if (!IsOwner) return;

        if(anim.PlayerState == PlayerAnimState.Attack || anim.PlayerState == PlayerAnimState.Punch)
        {
            // 공격 시, 데미지는 1번만 주도록 중복 확인
            if (attackObs.Add(obs))
            {
                obs.OnDamagedRpc();
            }
        }
    }

    #region 키 입력
    // 이동
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    // 달리기
    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.performed)
            isRunning = true;
        else if (context.canceled)
            isRunning = false;
    }

    // 공격
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        Attack();
    }

    // 마우스 휠을 통한 선택 아이템 변경
    public void OnChangeItem(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (anim.PlayerState == PlayerAnimState.Attack || anim.PlayerState == PlayerAnimState.Punch)
            return;

        float scrollY = context.ReadValue<Vector2>().y;

        if (scrollY > 0f)
        {
            itemManager.ChangeItemWheel(-1);
        }
        else if (scrollY < 0f)
        {
            itemManager.ChangeItemWheel(1);
        }
    }

    // 키보드 넘버를 통한 선택 아이템 변경
    public void OnSelectSlot(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (context.control is not KeyControl keyControl)
            return;

        if (anim.PlayerState == PlayerAnimState.Attack || anim.PlayerState == PlayerAnimState.Punch)
            return;

        switch (keyControl.keyCode)
        {
            case Key.Digit1:
                itemManager.ChangeItem(0);
                break;
            case Key.Digit2:
                itemManager.ChangeItem(1);
                break;
            case Key.Digit3:
                itemManager.ChangeItem(2);
                break;
            case Key.Digit4:
                itemManager.ChangeItem(3);
                break;
            case Key.Digit5:
                itemManager.ChangeItem(4);
                break;
        }
    }

    // 상호작용
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (anim.PlayerState == PlayerAnimState.Attack || anim.PlayerState == PlayerAnimState.Punch)
            return;

        Interact();
    }

    // 아이템 버리기
    public void OnDropItem(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (anim.PlayerState == PlayerAnimState.Attack || anim.PlayerState == PlayerAnimState.Punch)
            return;

        itemManager.DropItem(transform.position);
    }
    #endregion

    // 이동
    private void Move()
    {
        if (anim.PlayerState == PlayerAnimState.Attack || anim.PlayerState == PlayerAnimState.Punch)
            return;

        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;

        Vector3 velocity = new Vector3(
            moveDirection.x * currentSpeed,
            rb.linearVelocity.y,
            moveDirection.z * currentSpeed
        );

        rb.linearVelocity = velocity;

    }

    // 회전
    private void Rotate()
    {
        Vector3 lookDirection = new Vector3(moveInput.x, 0f, moveInput.y);

        if (lookDirection.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
        Quaternion smoothRotation = Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(smoothRotation);
    }

    // 공격
    void Attack()
    {
        if (anim.PlayerState == PlayerAnimState.Attack || anim.PlayerState == PlayerAnimState.Punch)
            return;

        Vector3 velocity = new Vector3(
            0,
            rb.linearVelocity.y,
            0
        );
        rb.linearVelocity = velocity;

        anim.SetAnimation(equipWeapon ? PlayerAnimState.Attack : PlayerAnimState.Punch);
        attackObs.Clear();
    }

    // 상호작용
    // 하나씩만 상호작용 하도록

    List<Interactable> Interactables = new List<Interactable>();
    Interactable nowInteractable;

    // 상호작용 가능한 오브젝트 추가
    public void AddInteractable(Interactable obj)
    {
        if (!IsOwner) return;
        Interactables.Add(obj);

        if (nowInteractable != null)
        {
            nowInteractable.Clear();
        }

        nowInteractable = obj;
        nowInteractable.OnInteract();
    }

    // 실제 상호작용
    public void Interact()
    {
        if (!IsOwner) return;

        if (nowInteractable != null)
        {
            if(nowInteractable.Interact())
            {
                RemoveInteractable(nowInteractable);
            }
        }
    }

    // 상호작용 오브젝트 제거
    public void RemoveInteractable(Interactable obj)
    {
        if (!IsOwner) return;

        if(!Interactables.Remove(obj)) return;

        // 다음 오브젝트로 변경
        if (nowInteractable == obj)
        {
            nowInteractable.Clear();
            nowInteractable = Interactables.Count > 0 ? Interactables[0] : null;

            if(nowInteractable != null)
                nowInteractable.OnInteract();
        }
    }
}
