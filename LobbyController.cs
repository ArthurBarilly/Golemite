using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using Steamworks;
using UnityEngine.UI;
using System.Linq;

public class LobbyController : MonoBehaviour
{
    public static LobbyController Instance;
    public List<PlayerObjectController> GamePlayers => Manager != null ? Manager.GamePlayers : null;

    [Header("UI texts")]
    public Text LobbyNameText;
    public Text CodeLobbyText;

    [Header("Player")]
    public GameObject PlayerListViewContent;
    public GameObject PlayerListItemPrefab;
    public GameObject LocalPlayerObject;

    [Header("Données")]
    public ulong CurrentLobbyID;
    public bool PlayerItemCreated = false;
    public string CurrentShortCode;
    private List<PlayerListItem> PlayerListItems = new List<PlayerListItem>();
    public PlayerObjectController LocalPlayerController;

    [Header("Prets")]
    public Button StartGameButton;
    public Text ReadyButtonText;

    private CustomNetworkManager manager;

    private CustomNetworkManager Manager
    {
        get
        {
            if (manager != null) { return manager; }
            return manager = NetworkManager.singleton as CustomNetworkManager;
        }
    }

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
    }

    public void StartGame()
    {
        if (Manager != null)
        {
            Manager.DemarrerPartieDepuisLobby();
        }
    }

    public void ReadyPlayer()
    {
        if (LocalPlayerController != null)
        {
            LocalPlayerController.ChangeReady();
        }
        else
        {
            Debug.LogWarning("Pas de LocalPlayerController");
            FindLocalPlayer();
            if (LocalPlayerController != null)
            {
                LocalPlayerController.ChangeReady();
            }
        }
    }

    public void UpdateButton()
    {
        if (LocalPlayerController.Ready)
        {
            ReadyButtonText.text = "Unready";
        }
        else
        {
            ReadyButtonText.text = "Ready";
        }
    }

    public void CheckIfAllReady()
    {
        bool AllReady = false;

        foreach (PlayerObjectController player in Manager.GamePlayers)
        {
            if (player.Ready)
            {
                AllReady = true;
            }
            else
            {
                AllReady = false;
                break;
            }
        }

        if (AllReady)
        {
            if (LocalPlayerController.PlayerIDNumber == 1)
            {
                StartGameButton.interactable = true;
            }
            else
            {
                StartGameButton.interactable = false;
            }
        }
        else
        {
            StartGameButton.interactable = false;
        }
    }


    public void UpdateLobbyName()
    {
        CurrentLobbyID = Manager.GetComponent<SteamLobby>().currentLobbyID;
        LobbyNameText.text = SteamMatchmaking.GetLobbyData(new CSteamID(CurrentLobbyID), "name");
        if (CodeLobbyText != null)
        {
            CodeLobbyText.text = "CODE : " + CurrentLobbyID.ToString();
        }
    }

    public void UpdatePlayerList()
    {
        if (!PlayerItemCreated) { CreatedHostPlayerItem(); }
        if (PlayerListItems.Count < Manager.GamePlayers.Count) { CreateClientPlayeerItem(); }
        if (PlayerListItems.Count > Manager.GamePlayers.Count) { RemovePlayerItem(); }
        if (PlayerListItems.Count == Manager.GamePlayers.Count) { UpdatePlayerItem(); }
    }

    public void CopierCodePressePapier()
    {
        if (CurrentLobbyID > 0)
        {
            GUIUtility.systemCopyBuffer = CurrentLobbyID.ToString();
            StartCoroutine(EffetCodeCopie());
        }
    }

    private IEnumerator EffetCodeCopie()
    {
        if (CodeLobbyText != null)
        {
            CodeLobbyText.text = "COPIÉ !";
            yield return new WaitForSeconds(1.5f);
            CodeLobbyText.text = "CODE : " + CurrentLobbyID.ToString();
        }
    }

    public void FindLocalPlayer()
    {
        if (NetworkClient.localPlayer != null)
        {
            LocalPlayerObject = NetworkClient.localPlayer.gameObject;
            LocalPlayerController = LocalPlayerObject.GetComponent<PlayerObjectController>();
        }
        else
        {
            PlayerObjectController localScript = FindObjectsOfType<PlayerObjectController>()
                .FirstOrDefault(p => p.isLocalPlayer);

            if (localScript != null)
            {
                LocalPlayerController = localScript;
                LocalPlayerObject = localScript.gameObject;
            }
        }
    }

    public void CreatedHostPlayerItem()
    {
        if (this == null || gameObject == null || PlayerListViewContent == null || PlayerListItemPrefab == null)
        {
            return;
        }
        foreach (PlayerObjectController player in Manager.GamePlayers)
        {
            GameObject newPlayerItem = Instantiate(PlayerListItemPrefab) as GameObject;
            PlayerListItem newPlayerItemScript = newPlayerItem.GetComponent<PlayerListItem>();

            newPlayerItemScript.PlayerName = player.PlayerName;
            newPlayerItemScript.ConnectionID = player.ConnectionID;
            newPlayerItemScript.PlayerSteamID = player.PlayerSteamID;
            newPlayerItemScript.Ready = player.Ready;
            newPlayerItemScript.SetPlayerValue();
            newPlayerItemScript.UpdateCharacterIcon(player.characterIndex);

            newPlayerItem.transform.SetParent(PlayerListViewContent.transform);
            newPlayerItem.transform.localScale = Vector3.one;

            PlayerListItems.Add(newPlayerItemScript);
        }
        PlayerItemCreated = true;
    }

    public void CreateClientPlayeerItem()
    {
        if (this == null || gameObject == null || PlayerListViewContent == null || PlayerListItemPrefab == null)
        {
            return;
        }
        foreach (PlayerObjectController player in Manager.GamePlayers)
        {
            if (!PlayerListItems.Any(b => b.ConnectionID == player.ConnectionID))
            {
                GameObject newPlayerItem = Instantiate(PlayerListItemPrefab) as GameObject;
                PlayerListItem newPlayerItemScript = newPlayerItem.GetComponent<PlayerListItem>();

                newPlayerItemScript.PlayerName = player.PlayerName;
                newPlayerItemScript.ConnectionID = player.ConnectionID;
                newPlayerItemScript.PlayerSteamID = player.PlayerSteamID;
                newPlayerItemScript.Ready = player.Ready;
                newPlayerItemScript.SetPlayerValue();
                newPlayerItemScript.UpdateCharacterIcon(player.characterIndex);

                newPlayerItem.transform.SetParent(PlayerListViewContent.transform);
                newPlayerItem.transform.localScale = Vector3.one;

                PlayerListItems.Add(newPlayerItemScript);
            }
        }
    }

    public void UpdatePlayerItem()
    {
        if (this == null || gameObject == null) return;
        foreach (PlayerObjectController player in Manager.GamePlayers)
        {
            foreach (PlayerListItem PlayerListItemScript in PlayerListItems)
            {
                if (PlayerListItemScript != null && PlayerListItemScript.ConnectionID == player.ConnectionID)
                {
                    PlayerListItemScript.PlayerName = player.PlayerName;
                    PlayerListItemScript.Ready = player.Ready;
                    PlayerListItemScript.SetPlayerValue();
                    PlayerListItemScript.UpdateCharacterIcon(player.characterIndex);
                    if (player == LocalPlayerController)
                    {
                        UpdateButton();
                    }
                }
            }
        }
        CheckIfAllReady();
        CharacterSelection charSelect = FindObjectOfType<CharacterSelection>();
        if (charSelect != null)
        {
            charSelect.RefreshAllSlotsVisuals();
        }
    }

    public void RemovePlayerItem()
    {
        if (this == null || gameObject == null) return;

        List<PlayerListItem> PlayerListItemsToRemove = new List<PlayerListItem>();

        foreach (PlayerListItem PlayerListItemScript in PlayerListItems)
        {
            if (PlayerListItemScript == null) continue;

            if (Manager == null || Manager.GamePlayers == null || !Manager.GamePlayers.Any(b => b.ConnectionID == PlayerListItemScript.ConnectionID))
            {
                PlayerListItemsToRemove.Add(PlayerListItemScript);
            }
        }

        if (PlayerListItemsToRemove.Count > 0)
        {
            foreach (PlayerListItem PlayerListItemToRemove in PlayerListItemsToRemove)
            {
                if (PlayerListItemToRemove != null)
                {
                    GameObject ObjectToRemove = PlayerListItemToRemove.gameObject;
                    PlayerListItems.Remove(PlayerListItemToRemove);

                    if (ObjectToRemove != null)
                    {
                        Destroy(ObjectToRemove);
                    }
                }
            }
        }
    }
}