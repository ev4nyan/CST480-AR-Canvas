using UnityEngine;
using UnityEngine.UI;

public class GptGenerateButtonCreator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GptImageGenerator gptGenerator;

    [Header("Button Settings")]
    [SerializeField] private string buttonLabel = "Generate with GPT";
    [SerializeField] private Vector2 anchoredPosition = new Vector2(0f, 80f);
    [SerializeField] private Vector2 size = new Vector2(260f, 70f);

    private void Start()
    {
        if (gptGenerator == null)
        {
            gptGenerator = FindObjectOfType<GptImageGenerator>();
        }

        if (gptGenerator == null)
        {
            Debug.LogError("GptGenerateButtonCreator: No GptImageGenerator found in the scene.");
            return;
        }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("GptGenerateButtonCreator: No Canvas found in the scene.");
            return;
        }

        // Create the button GameObject
        GameObject buttonGO = new GameObject("GenerateWithGptButton", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonGO.transform.SetParent(canvas.transform, false);

        RectTransform rectTransform = buttonGO.GetComponent<RectTransform>();
        rectTransform.sizeDelta = size;
        rectTransform.anchorMin = new Vector2(0.5f, 0f);
        rectTransform.anchorMax = new Vector2(0.5f, 0f);
        rectTransform.pivot = new Vector2(0.5f, 0f);
        rectTransform.anchoredPosition = anchoredPosition;

        Image image = buttonGO.GetComponent<Image>();
        image.color = new Color(0.18f, 0.5f, 0.9f, 0.9f);

        // Create the text child
        GameObject textGO = new GameObject("Text", typeof(RectTransform), typeof(Text));
        textGO.transform.SetParent(buttonGO.transform, false);

        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textGO.GetComponent<Text>();
        text.text = buttonLabel;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontSize = 24;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        // Wire up the button click
        Button button = buttonGO.GetComponent<Button>();
        button.onClick.AddListener(gptGenerator.OnGenerateButtonPressed);
    }
}

