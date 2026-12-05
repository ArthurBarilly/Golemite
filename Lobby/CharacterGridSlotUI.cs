using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CharacterGridSlotUI : MonoBehaviour, IPointerClickHandler
{
    [Header("UI du prelock")]
    [SerializeField] private Image portraitImage;
    [SerializeField] private Image roleIconImage;
    [SerializeField] private GameObject selectedBorder;
    [SerializeField] private GameObject lockedOverlay;

    private int characterIndex;
    private CharacterSelection selectionManager;
    private bool isTakenByOther = false;

    public void Setup(int index, CharacterData data, CharacterSelection manager)
    {
        characterIndex = index;
        selectionManager = manager;

        if (portraitImage != null)
            portraitImage.sprite = data.characterSquareIcon != null ? data.characterSquareIcon : data.characterSprite;

        if (roleIconImage != null)
        {
            roleIconImage.sprite = data.roleIcon;
            roleIconImage.enabled = data.roleIcon != null;
        }

        UpdateVisualState(false, false);
    }

    public void UpdateVisualState(bool isSelectedByMe, bool isTakenByAlly)
    {
        isTakenByOther = isTakenByAlly;

        if (selectedBorder != null) selectedBorder.SetActive(isSelectedByMe);
        if (lockedOverlay != null) lockedOverlay.SetActive(isTakenByAlly);
        if (portraitImage != null)
        {
            if (isTakenByAlly)
            {
                portraitImage.color = new Color(0.4f, 0.4f, 0.4f, 1f);
            }
            else
            {
                portraitImage.color = Color.white;
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (selectionManager == null) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (!isTakenByOther)
            {
                selectionManager.SelectCharacter(characterIndex);
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            selectionManager.InspectCharacter(characterIndex);
        }
    }
}