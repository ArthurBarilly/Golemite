using UnityEngine;
using TMPro;

public class MenuRejoindre : MonoBehaviour
{
    [Header("Composants UI")]
    [SerializeField] private TMP_InputField codeInputField;

    public void ClicRejoindreLobby()
    {
        if (codeInputField != null && SteamLobby.Instance != null)
        {
            SteamLobby.Instance.RejoindreLobbyViaCodeString(codeInputField.text);
        }
        else
        {
            Debug.LogError("Pas de code ou steamlobby pas instancié");
        }
    }
}