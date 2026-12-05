using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterInfoManager : MonoBehaviour
{
    [Header("Pannealsl")]
    public GameObject infoPanelRoot;
    public GameObject lobbyPanelRoot;

    [Header("Datas")]
    public CharacterData[] allCharactersData;
    private int currentIndex = 0;

    [Header("UI des Characters")]
    public TMP_Text characterNameText;
    public Image characterImage;
    public Image characterRoleIcon;
    public TMP_Text characterDescriptionText;

    [Header("UI Spells (avec 0 le Passif et de 1 à 3 les Capas)")]
    public Image[] spellIcons;
    public TMP_Text[] spellNameTexts;
    public TMP_Text[] spellDescriptionTexts;

    [Header("Superpositions des evos")]
    public AbilityEvolutionSidePanelUI[] evolutionSidePanels;

    private void Awake()
    {
        if (infoPanelRoot != null) infoPanelRoot.SetActive(false);
    }

    public void OpenForCharacter(int index)
    {
        if (allCharactersData == null || index < 0 || index >= allCharactersData.Length) return;

        currentIndex = index;
        UpdateCharacterInfoUI();

        if (lobbyPanelRoot != null) lobbyPanelRoot.SetActive(false);
        if (infoPanelRoot != null) infoPanelRoot.SetActive(true);
    }

    public void CloseInfoPanel()
    {
        if (infoPanelRoot != null) infoPanelRoot.SetActive(false);
        if (lobbyPanelRoot != null) lobbyPanelRoot.SetActive(true);
    }

    private void UpdateCharacterInfoUI()
    {
        CharacterData currentData = allCharactersData[currentIndex];
        if (currentData == null) return;

        if (characterNameText != null) characterNameText.text = currentData.characterName;
        if (characterImage != null) characterImage.sprite = currentData.characterSprite;
        if (characterDescriptionText != null) characterDescriptionText.text = currentData.characterDescription;

        if (characterRoleIcon != null)
        {
            characterRoleIcon.sprite = currentData.roleIcon;
            characterRoleIcon.enabled = currentData.roleIcon != null;
        }

        for (int i = 0; i < spellIcons.Length; i++)
        {
            if (i == 0)
            {
                if (spellIcons[0] != null) spellIcons[0].sprite = currentData.PassiveSprite;
                if (spellNameTexts != null && spellNameTexts.Length > 0 && spellNameTexts[0] != null)
                    spellNameTexts[0].text = currentData.PassiveName;
                if (spellDescriptionTexts != null && spellDescriptionTexts.Length > 0 && spellDescriptionTexts[0] != null)
                    spellDescriptionTexts[0].text = currentData.PassiveDescription;
            }
            else
            {
                int branchIndex = i - 1;

                if (currentData.spellBranches != null && branchIndex < currentData.spellBranches.Length && currentData.spellBranches[branchIndex] != null)
                {
                    AbilityBranchData branch = currentData.spellBranches[branchIndex];
                    Ability baseAbility = branch.defaultAbility;

                    if (baseAbility != null)
                    {
                        if (spellIcons[i] != null) spellIcons[i].sprite = baseAbility.abilityIcon;
                        if (spellNameTexts != null && i < spellNameTexts.Length && spellNameTexts[i] != null)
                            spellNameTexts[i].text = baseAbility.abilityName;
                        if (spellDescriptionTexts != null && i < spellDescriptionTexts.Length && spellDescriptionTexts[i] != null)
                            spellDescriptionTexts[i].text = baseAbility.description;
                    }

                    if (evolutionSidePanels != null && branchIndex < evolutionSidePanels.Length && evolutionSidePanels[branchIndex] != null)
                    {
                        evolutionSidePanels[branchIndex].Setup(branch);
                    }
                }
                else
                {
                    if (spellIcons[i] != null) spellIcons[i].sprite = null;
                    if (evolutionSidePanels != null && branchIndex < evolutionSidePanels.Length && evolutionSidePanels[branchIndex] != null)
                    {
                        evolutionSidePanels[branchIndex].Setup(null);
                    }
                }
            }
        }
    }
}