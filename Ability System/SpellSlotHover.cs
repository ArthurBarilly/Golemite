using UnityEngine;
using UnityEngine.EventSystems;

public class SpellSlotHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private AbilityBranchData currentBranch;

    public void SetBranchData(AbilityBranchData branch)
    {
        currentBranch = branch;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentBranch != null && SpellTooltipUI.Instance != null)
        {
            SpellTooltipUI.Instance.ShowTooltip(currentBranch);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (SpellTooltipUI.Instance != null)
        {
            SpellTooltipUI.Instance.HideTooltip();
        }
    }
}