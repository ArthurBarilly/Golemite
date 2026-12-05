using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSelection : MonoBehaviour
{
    [Header("Manager")]
    public CharacterInfoManager characterInfoManager;

    [Header("Grille ScrollView")]
    public Transform gridContentContainer;
    public GameObject characterSlotPrefab;

    public int selectedCharacter = 0;
    private List<CharacterGridSlotUI> spawnedSlots = new List<CharacterGridSlotUI>();

    void Start()
    {
        GenerateCharacterGrid();
        // On garantit des perso differents pour chaque joueurs
        int initialIndex = 0;
        if (characterInfoManager != null && characterInfoManager.allCharactersData != null)
        {
            for (int i = 0; i < characterInfoManager.allCharactersData.Length; i++)
            {
                if (!IsCharacterTakenByOtherPlayer(i))
                {
                    initialIndex = i;
                    break;
                }
            }
        }

        SelectCharacter(initialIndex);
    }

    private void GenerateCharacterGrid()
    {
        if (characterInfoManager == null || gridContentContainer == null || characterSlotPrefab == null) return;

        foreach (Transform child in gridContentContainer)
        {
            Destroy(child.gameObject);
        }
        spawnedSlots.Clear();

        CharacterData[] characters = characterInfoManager.allCharactersData;
        for (int i = 0; i < characters.Length; i++)
        {
            GameObject slotObj = Instantiate(characterSlotPrefab, gridContentContainer);
            if (slotObj.TryGetComponent<CharacterGridSlotUI>(out var slotUI))
            {
                slotUI.Setup(i, characters[i], this);
                spawnedSlots.Add(slotUI);
            }
        }
    }

    // Clic Gauche
    public void SelectCharacter(int index)
    {
        if (LobbyController.Instance != null && LobbyController.Instance.LocalPlayerController != null)
        {
            if (LobbyController.Instance.LocalPlayerController.Ready) return;
        }

        if (IsCharacterTakenByOtherPlayer(index)) return;

        selectedCharacter = index;
        UpdateSelectionUI();
    }

    // Clic Droit
    public void InspectCharacter(int index)
    {
        if (characterInfoManager != null)
        {
            characterInfoManager.OpenForCharacter(index);
        }
    }

    private void UpdateSelectionUI()
    {
        if (characterInfoManager == null || characterInfoManager.allCharactersData == null) return;

        CharacterData[] characters = characterInfoManager.allCharactersData;
        if (characters == null || selectedCharacter < 0 || selectedCharacter >= characters.Length) return;

        CharacterData current = characters[selectedCharacter];

        if (LobbyController.Instance != null && LobbyController.Instance.LocalPlayerController != null)
        {
            LobbyController.Instance.LocalPlayerController.CmdUpdateCharacterSelection(selectedCharacter);
        }

        RefreshAllSlotsVisuals();
    }

    public void RefreshAllSlotsVisuals()
    {
        for (int i = 0; i < spawnedSlots.Count; i++)
        {
            bool isMe = (i == selectedCharacter);
            bool isTaken = IsCharacterTakenByOtherPlayer(i);
            spawnedSlots[i].UpdateVisualState(isMe, isTaken);
        }
    }

    private bool IsCharacterTakenByOtherPlayer(int characterIndex)
    {
        if (LobbyController.Instance == null || LobbyController.Instance.GamePlayers == null) return false;

        foreach (PlayerObjectController player in LobbyController.Instance.GamePlayers)
        {
            if (player != null && player != LobbyController.Instance.LocalPlayerController && player.characterIndex == characterIndex)
            {
                return true;
            }
        }
        return false;
    }
}