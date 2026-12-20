using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class AbilityOptionButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;

    private Ability abilityData;
    private System.Action<Ability> onClickCallback;
    public void Setup(Ability ability, System.Action<Ability> onClick)
    {
        abilityData = ability;
        onClickCallback = onClick;

        if (iconImage != null && ability != null)
        {
            iconImage.sprite = ability.abilityIcon;
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                onClickCallback?.Invoke(abilityData);
                if (AbilityTooltipUI.Instance != null) AbilityTooltipUI.Instance.Hide();
            });
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (abilityData != null && AbilityTooltipUI.Instance != null)
        {
            AbilityTooltipUI.Instance.Show(abilityData.abilityName, $"Capa : {abilityData.abilityName}\nCd : {abilityData.cooldown}sec");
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