using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SpellTooltipUI : MonoBehaviour
{
    public static SpellTooltipUI Instance;

    [Header("UI Base")]
    public Text baseSpellName;
    public Image baseSpellIcon;
    public Text baseSpellDescription;

    [Header("UI Upgrade 1")]
    public GameObject upgrade1Container;
    public Text upgrade1Name;
    public Image upgrade1Icon;
    public Text upgrade1Description;

    [Header("UI Upgrade 2")]
    public GameObject upgrade2Container;
    public Text upgrade2Name;
    public Image upgrade2Icon;
    public Text upgrade2Description;

    private void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    public void ShowTooltip(AbilityBranchData branch)
    {
        if (branch == null) return;

        if (branch.defaultAbility != null)
        {
            if (baseSpellName != null) baseSpellName.text = branch.defaultAbility.abilityName;
            if (baseSpellIcon != null) baseSpellIcon.sprite = branch.defaultAbility.abilityIcon;
            if (baseSpellDescription != null) baseSpellDescription.text = branch.defaultAbility.description;
        }

        if (branch.upgradeOptions != null && branch.upgradeOptions.Length > 0 && branch.upgradeOptions[0] != null)
        {
            if (upgrade1Container != null) upgrade1Container.SetActive(true);
            if (upgrade1Name != null) upgrade1Name.text = branch.upgradeOptions[0].abilityName;
            if (upgrade1Icon != null) upgrade1Icon.sprite = branch.upgradeOptions[0].abilityIcon;
            if (upgrade1Description != null) upgrade1Description.text = branch.upgradeOptions[0].description;
        }
        else if (upgrade1Container != null)
        {
            upgrade1Container.SetActive(false);
        }

        if (branch.upgradeOptions != null && branch.upgradeOptions.Length > 1 && branch.upgradeOptions[1] != null)
        {
            if (upgrade2Container != null) upgrade2Container.SetActive(true);
            if (upgrade2Name != null) upgrade2Name.text = branch.upgradeOptions[1].abilityName;
            if (upgrade2Icon != null) upgrade2Icon.sprite = branch.upgradeOptions[1].abilityIcon;
            if (upgrade2Description != null) upgrade2Description.text = branch.upgradeOptions[1].description;
        }
        else if (upgrade2Container != null)
        {
            upgrade2Container.SetActive(false);
        }

        gameObject.SetActive(true);
    }

    public void HideTooltip()
    {
        gameObject.SetActive(false);
    }
}