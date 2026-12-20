using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class AbilitySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Slot")]
    [SerializeField] private Image currentAbilityIcon;
    [SerializeField] private Button upgradeButton;

    [Header("OverSettings")]
    [SerializeField] private GameObject optionsContainer;
    [SerializeField] private Transform optionsParent;
    [SerializeField] private GameObject optionButtonPrefab;

    private int slotIndex;
    private Ability currentAbility;
    private AbilityBranchData branchData;
    private PlayerAbilityProgression playerProgression;

    public void SetupSlot(int index, PlayerAbilityProgression progression)
    {
        slotIndex = index;
        playerProgression = progression;

        branchData = slotIndex switch
        {
            0 => progression.slot1Branch,
            1 => progression.slot2Branch,
            2 => progression.slot3Branch,
            _ => null
        };

        if (optionsContainer != null) optionsContainer.SetActive(false);

        RefreshUI();
    }

    public void RefreshUI()
    {
        if (playerProgression == null) return;

        PlayerAbilityCaster caster = playerProgression.GetComponent<PlayerAbilityCaster>();

        if (caster != null && caster.hotbar != null && slotIndex < caster.hotbar.Length)
        {
            currentAbility = caster.hotbar[slotIndex];
        }
        else
        {
            currentAbility = null;
        }

        if (currentAbilityIcon != null)
        {
            if (currentAbility != null && currentAbility.abilityIcon != null)
            {
                currentAbilityIcon.gameObject.SetActive(true);
                currentAbilityIcon.sprite = currentAbility.abilityIcon;
            }
            else
            {
                currentAbilityIcon.gameObject.SetActive(false);
            }
        }

        bool canUpgrade = slotIndex switch
        {
            0 => playerProgression.canUpgrade1,
            1 => playerProgression.canUpgrade2,
            2 => playerProgression.canUpgrade3,
            _ => false
        };

        if (upgradeButton != null)
        {
            upgradeButton.gameObject.SetActive(canUpgrade);
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(OnUpgradeButtonClicked);
        }
    }

    private void OnUpgradeButtonClicked()
    {
        if (optionsContainer == null) return;
        bool isActive = !optionsContainer.activeSelf;
        optionsContainer.SetActive(isActive);

        if (isActive)
        {
            GenererOptionsAmelioration();
        }
    }

    private void GenererOptionsAmelioration()
    {
        if (optionsParent == null) return;

        foreach (Transform child in optionsParent)
        {
            Destroy(child.gameObject);
        }

        if (branchData == null || branchData.upgradeOptions == null) return;

        foreach (Ability optionAbility in branchData.upgradeOptions)
        {
            if (optionAbility == null) continue;

            GameObject btnObj = Instantiate(optionButtonPrefab, optionsParent);
            if (btnObj.TryGetComponent<AbilityOptionButtonUI>(out var optionUI))
            {
                optionUI.Setup(optionAbility, OnSelectUpgradeOption);
            }
        }
    }

    private void OnSelectUpgradeOption(Ability selectedAbility)
    {
        if (playerProgression != null)
        {
            playerProgression.ApplyUpgrade(slotIndex, selectedAbility);
            if (optionsContainer != null) optionsContainer.SetActive(false);
            RefreshUI();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentAbility != null && AbilityTooltipUI.Instance != null)
        {
            AbilityTooltipUI.Instance.Show(currentAbility.abilityName, $"Cooldown : {currentAbility.cooldown}s");
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (AbilityTooltipUI.Instance != null)
        {
            AbilityTooltipUI.Instance.Hide();
        }
    }
}