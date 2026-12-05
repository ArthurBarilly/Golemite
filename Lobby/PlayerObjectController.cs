using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using Steamworks;

public class PlayerObjectController : NetworkBehaviour
{
    [Header("PlayerData")]
    [SyncVar] public int ConnectionID;
    [SyncVar] public int PlayerIDNumber;
    [SyncVar] public ulong PlayerSteamID;
    [SyncVar(hook = nameof(PlayerNameUpdate))] public string PlayerName; //appelle la fct des que ça change
    [SyncVar(hook = nameof(PlayerReadyUpdate))] public bool Ready;
    [SyncVar(hook = nameof(OnCharacterIndexUpdate))] public int characterIndex = 0; //Pour le choix du perso

    private CustomNetworkManager manager;

    private CustomNetworkManager Manager
    {
        get
        {
            if (manager != null) { return manager; }
            return manager = NetworkManager.singleton as CustomNetworkManager;
        }
    }

    private void OnCharacterIndexUpdate(int oldValue, int newValue)
    {
        if (isClient)
        {
            LobbyController.Instance.UpdatePlayerList();
        }
    }

    [Command]
    public void CmdUpdateCharacterSelection(int newIndex)
    {
        if (this.Ready) return;

        this.characterIndex = newIndex;
    }

    [Command]
    public void CmdSendChat(string message)
    {
        RpcRelayChatToClients(message);
    }

    [ClientRpc]
    public void RpcRelayChatToClients(string message)
    {
        if (ChatManager.Singleton != null)
        {
            ChatManager.Singleton.OnReceiveMessageFromServer(message);
        }
    }

    private void PlayerReadyUpdate(bool oldValue, bool newValue)
    {
        if (isServer)
        {
            this.Ready = newValue;
        }
        if (isClient)
        {
            LobbyController.Instance.UpdatePlayerList();
        }
    }

    [Command]
    private void CmdSetPlayerReady()
    {
        this.PlayerReadyUpdate(this.Ready, !this.Ready);
    }

    public void ChangeReady()
    {
        if (isLocalPlayer)
        {
            CmdSetPlayerReady();
        }
    }

    public override void OnStartAuthority()
    {
        CmdSetPlayerName(SteamFriends.GetPersonaName().ToString());
        gameObject.name = "LocalGamePlayer";
        LobbyController.Instance.FindLocalPlayer();
        LobbyController.Instance.UpdateLobbyName();
    }
    public override void OnStartClient()
    {
        Manager.GamePlayers.Add(this);

        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Lobby")
        {
            if (LobbyController.Instance != null)
            {
                LobbyController.Instance.UpdateLobbyName();
                LobbyController.Instance.UpdatePlayerList();
            }
        }
    }

    public override void OnStopClient()
    {
        if (LobbyController.Instance != null && Manager != null)
        {
            Manager.GamePlayers.Remove(this);
            LobbyController.Instance.UpdatePlayerList();
        }
    }

    [Command]
    private void CmdSetPlayerName(string playerName)
    {
        this.PlayerNameUpdate(this.PlayerName, playerName);
    }


    public void PlayerNameUpdate(string oldValue, string newValue)
    {
        if (isServer)
        {
            this.PlayerName = newValue;
        }
        if (isClient)
        {
            LobbyController.Instance.UpdatePlayerList();
        }
    }
}
