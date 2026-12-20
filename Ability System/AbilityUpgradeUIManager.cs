using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityUpgradeUIManager : MonoBehaviour
{
    public static AbilityUpgradeUIManager Instance { get; private set; }

    [Header("Pannel")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button closeButton;

    [Header("Slots")]
    [SerializeField] private Transform slotsContainer;
    [SerializeField] private GameObject abilitySlotPrefab;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (menuPanel != null) menuPanel.SetActive(false);
        if (closeButton != null) closeButton.onClick.AddListener(FermerMenu);
    }

    public bool IsMenuOpen()
    {
        return menuPanel != null && menuPanel.activeSelf;
    }

    public void ToggleMenu(PlayerAbilityProgression playerProgression)
    {
        if (IsMenuOpen())
        {
            FermerMenu();
        }
        else
        {
            OuvrirMenu(playerProgression);
        }
    }

    public void OuvrirMenu(PlayerAbilityProgression playerProgression)
    {
        if (playerProgression == null) return;

        if (menuPanel != null) menuPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        foreach (Transform child in slotsContainer)
        {
            Destroy(child.gameObject);
        }

        bool[] hasAbilities = new bool[]
        {
            playerProgression.hasAbility1,
            playerProgression.hasAbility2,
            playerProgression.hasAbility3
        };

        for (int i = 0; i < 3; i++)
        {
            if (hasAbilities[i])
            {
                GameObject slotObj = Instantiate(abilitySlotPrefab, slotsContainer, false);
                slotObj.transform.localScale = Vector3.one;
                if (slotObj.TryGetComponent<AbilitySlotUI>(out var slotUI))
                {
                    slotUI.SetupSlot(i, playerProgression);
                }
            }
        }
    }

    public void FermerMenu()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (AbilityTooltipUI.Instance != null) AbilityTooltipUI.Instance.Hide();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}