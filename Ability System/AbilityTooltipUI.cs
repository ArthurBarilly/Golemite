using UnityEngine;
using TMPro;

public class AbilityTooltipUI : MonoBehaviour
{
    public static AbilityTooltipUI Instance { get; private set; }

    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Vector2 offset = new Vector2(15f, -15f);

    private RectTransform rectTransform;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }else {
            Destroy(gameObject);
        }
        rectTransform = GetComponent<RectTransform>();
        Hide();
    }

    private void Update()
    {
        if (gameObject.activeSelf)
        {
            Vector2 mousePos = Input.mousePosition;
            rectTransform.position = mousePos + offset;
        }
    }

    public void Show(string title, string description)
    {
        if (nameText != null) nameText.text = title;
        if (descriptionText != null) descriptionText.text = description;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}