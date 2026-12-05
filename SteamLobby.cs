using System.Collections;
using System.Collections.Generic;
using Mirror;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class SteamLobby : MonoBehaviour
{
    public static SteamLobby Instance;

    [Header("Callbacks")]
    protected Callback<LobbyCreated_t> LobbyCreated;
    protected Callback<GameLobbyJoinRequested_t> JoinRequested;
    protected Callback<LobbyEnter_t> LobbyEntered;

    public ulong currentLobbyID;
    private const string hostAddressKey = "HostAddress";
    private CustomNetworkManager networkManager;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (!SteamManager.Initialized) { return; }

        networkManager = GetComponent<CustomNetworkManager>();
        LobbyCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
        JoinRequested = Callback<GameLobbyJoinRequested_t>.Create(OnJoinRequested);
        LobbyEntered = Callback<LobbyEnter_t>.Create(OnLobbyEntered);
    }

    public void HostLobby()
    {
        SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, networkManager.maxConnections);
    }

    private void OnLobbyCreated(LobbyCreated_t callback)
    {
        if (callback.m_eResult != EResult.k_EResultOK)
        {
            Debug.Log("Echec création du Lobby");
            return;
        }

        currentLobbyID = callback.m_ulSteamIDLobby;

        Debug.Log($"Lobby créé avec le code : {currentLobbyID}");
        GUIUtility.systemCopyBuffer = currentLobbyID.ToString();

        networkManager.StartHost();
        SteamMatchmaking.SetLobbyData(new CSteamID(currentLobbyID), hostAddressKey, SteamUser.GetSteamID().ToString());
        SteamMatchmaking.SetLobbyData(new CSteamID(currentLobbyID), "name", SteamFriends.GetPersonaName().ToString() + "'s LOBBY");
    }

    public void RejoindreLobbyViaCodeString(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            Debug.LogError("Code vide");
            return;
        }

        if (ulong.TryParse(code, out ulong result))
        {
            CSteamID steamLobbyID = new CSteamID(result);
            Debug.Log($"Tentative de co via : {result}...");
            SteamMatchmaking.JoinLobby(steamLobbyID);
        }
        else
        {
            Debug.LogError("Erreur de format(que les chiffres)");
        }
    }

    private void OnJoinRequested(GameLobbyJoinRequested_t callback)
    {
        SteamMatchmaking.JoinLobby(callback.m_steamIDLobby);
    }

    private void OnLobbyEntered(LobbyEnter_t callback)
    {
        // Pour tt le monde
        currentLobbyID = callback.m_ulSteamIDLobby;

        // Clients
        if (NetworkServer.active) { return; }

        networkManager.networkAddress = SteamMatchmaking.GetLobbyData(new CSteamID(callback.m_ulSteamIDLobby), hostAddressKey);
        networkManager.StartClient();
        Debug.Log("lobby rejoint");
    }
}