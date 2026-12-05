using Steamworks;
using UnityEngine;

public class LobbyUI : MonoBehaviour
{
    public void OuvrirInvitationSteam()
    {
        if (SteamManager.Initialized)
        {
            SteamFriends.ActivateGameOverlay("InviteToLobby");
        }
    }
}