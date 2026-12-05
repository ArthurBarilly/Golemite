using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using Steamworks;

public class CustomNetworkManager : NetworkManager
{
    [SerializeField] private PlayerObjectController GamePlayerPrefab;

    [Header("Persos")]
    public GameObject[] spawnableCharacterPrefabs;
    public List<PlayerObjectController> GamePlayers { get; } = new List<PlayerObjectController>();

    [Header("Scenes")]
    [SerializeField] private string sceneParDefaut = "pj";//mettre spawn quand scene créée
    private string derniereSceneDeJeu;

    private class DonneesJoueur
    {
        public NetworkConnectionToClient conn;
        public int characterIndex;
    }

    private List<DonneesJoueur> donneesJoueursSauvegardees = new List<DonneesJoueur>();

    public override void Start()
    {
        base.Start();
        derniereSceneDeJeu = sceneParDefaut;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        NetworkServer.RegisterHandler<ChatMessageMessage>(OnServerReceiveChatMessage);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        NetworkClient.RegisterHandler<ChatMessageMessage>(OnClientReceiveChatMessage);
    }

    private void OnServerReceiveChatMessage(NetworkConnectionToClient conn, ChatMessageMessage msg)
    {
        NetworkServer.SendToAll(msg);
    }

    private void OnClientReceiveChatMessage(ChatMessageMessage msg)
    {
        if (ChatManager.Singleton != null)
        {
            ChatManager.Singleton.OnReceiveMessageFromServer(msg.message);
        }
    }

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        if (SceneManager.GetActiveScene().name == "Lobby")
        {
            PlayerObjectController GamePlayerInstance = Instantiate(GamePlayerPrefab);
            GamePlayerInstance.ConnectionID = conn.connectionId;
            GamePlayerInstance.PlayerIDNumber = GamePlayers.Count + 1;
            GamePlayerInstance.PlayerSteamID = (ulong)SteamMatchmaking.GetLobbyMemberByIndex(new CSteamID(SteamLobby.Instance.currentLobbyID), GamePlayers.Count);
            NetworkServer.AddPlayerForConnection(conn, GamePlayerInstance.gameObject);
        }
    }

    public override void OnServerChangeScene(string newSceneName)
    {
        base.OnServerChangeScene(newSceneName);

        if (newSceneName != "Lobby")
        {
            donneesJoueursSauvegardees.Clear();
            foreach (PlayerObjectController player in GamePlayers)
            {
                donneesJoueursSauvegardees.Add(new DonneesJoueur
                {
                    conn = player.connectionToClient,
                    characterIndex = player.characterIndex
                });
            }
            Debug.Log("Données sauvegardées : " + donneesJoueursSauvegardees.Count + " joueurs");
        }

        if (NetworkServer.active && networkSceneName != "Lobby" && newSceneName == "Lobby")
        {
            derniereSceneDeJeu = networkSceneName;
        }
    }

    public override void OnServerSceneChanged(string sceneName)
    {
        Debug.Log("OnServerSceneChanged : " + sceneName + " | Données sauvegardées : " + donneesJoueursSauvegardees.Count);

        if (sceneName != "Lobby")
        {
            foreach (DonneesJoueur donnees in donneesJoueursSauvegardees)
            {
                if (donnees.conn == null) continue;

                Transform startPos = GetStartPosition();
                Vector3 spawnPos = startPos != null ? startPos.position : Vector3.zero;
                Quaternion spawnRot = startPos != null ? startPos.rotation : Quaternion.identity;

                int prefabIndex = donnees.characterIndex;
                if (prefabIndex < 0 || prefabIndex >= spawnableCharacterPrefabs.Length) prefabIndex = 0;

                GameObject gamePlayerInstance = Instantiate(spawnableCharacterPrefabs[prefabIndex], spawnPos, spawnRot);
                NetworkServer.Spawn(gamePlayerInstance, donnees.conn);
                NetworkServer.ReplacePlayerForConnection(donnees.conn, gamePlayerInstance, ReplacePlayerOptions.KeepAuthority);
            }
        }
    }

    public void DemarrerPartieDepuisLobby()
    {
        if (NetworkServer.active)
        {
            ServerChangeScene(derniereSceneDeJeu);
        }
    }
}