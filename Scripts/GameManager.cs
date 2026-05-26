using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField]
    CameraController cameraController;
    [SerializeField]
    Submit Submit;
    [SerializeField]
    GameObject clearUI;
    [SerializeField]
    ItemManager itemManager;

    PlayerController player; // 현재 플레이어
    // 접속중인 전체 플레이어
    public Dictionary<ulong, PlayerController> players { get; private set; } = new Dictionary<ulong, PlayerController>();

    // 초기화
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        isClear = false;

        QualitySettings.vSyncCount = 0;   // VSync 끄기
        Application.targetFrameRate = 60; // 60fps 고정
    }

    // 접속 끊김 처리
    private void OnEnable()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientDisconnectCallback += OnDisconnected;
    }

    private void OnDisable()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnDisconnected;
    }

    private void OnDisconnected(ulong clientId)
    {
        // 로컬 클라이언트가 끊긴 경우만 처리
        if (NetworkManager.Singleton != null && clientId == NetworkManager.Singleton.LocalClientId)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    // 플레이어 세팅 완료 시
    public void PlayerInitComplete(PlayerController player)
    {
        this.player = player;
        itemManager.SetPlayer(player);
    }

    // 접속 중인 플레이어 추가
    public void AddPlayer(ulong clientID, PlayerController player)
    {
        players.Add(clientID, player);
    }


    // 클리어 갱신
    public bool isClear { get; private set; } = false;
    public void SetClear(bool isClear)
    {
        this.isClear = isClear;
    }

    // 클리어 UI
    public void Clear()
    {
        clearUI.SetActive(true);
    }

    // 클리어 버튼 클릭 시, 재시작
    public void OnClear()
    {
        NetworkManager.Singleton.Shutdown();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Get 모음
    public PlayerController GetPlayer()
    {
        return player;
    }

    public ItemManager GetItemManager()
    {
        return itemManager;
    }

    public CameraController GetCameraController()
    {
        return cameraController;
    }
}