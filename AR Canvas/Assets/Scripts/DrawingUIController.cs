using UnityEngine;
using UnityEngine.UI;

public class DrawingUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StylusToScreenDrawing drawingScript;
    
    [Header("Tool Buttons")]
    [SerializeField] private Button pencilButton;
    [SerializeField] private Button eraserButton;
    [SerializeField] private Button clearButton;
    
    [Header("Color Buttons (12 colors)")]
    [SerializeField] private Button[] colorButtons;
    
    [Header("Size Buttons")]
    [SerializeField] private Button plusButton;
    [SerializeField] private Button minusButton;
    [SerializeField] private Text sizeDisplayText;
    
    [Header("Settings")]
    [SerializeField] private float minSize = 5f;
    [SerializeField] private float maxSize = 50f;
    [SerializeField] private float sizeStep = 5f;
    
    [Header("Predefined Colors")]
    [SerializeField] private Color[] predefinedColors = new Color[12]
    {
        Color.black,
        Color.white,
        Color.red,
        Color.green,
        Color.blue,
        Color.yellow,
        Color.cyan,
        Color.magenta,
        new Color(1f, 0.5f, 0f),
        new Color(0.5f, 0f, 0.5f),
        new Color(0.5f, 0.25f, 0f),
        Color.gray
    };
    
    private bool isErasing = false;
    private float currentSize = 10f;
    private Color currentColor = Color.red;
    private Color eraserColor = new Color(0, 0, 0, 0);

    private void Start()
    {
        SetupButtons();
        UpdateSizeDisplay();
        SetPencilMode();
    }

    private void SetupButtons()
    {
        if (pencilButton != null)
            pencilButton.onClick.AddListener(SetPencilMode);
        
        if (eraserButton != null)
            eraserButton.onClick.AddListener(SetEraserMode);

        if (clearButton != null)
            clearButton.onClick.AddListener(ClearCanvas);

        if (plusButton != null)
            plusButton.onClick.AddListener(IncreaseSize);
        
        if (minusButton != null)
            minusButton.onClick.AddListener(DecreaseSize);
        
        for (int i = 0; i < colorButtons.Length; i++)
        {
            if (colorButtons[i] != null && i < predefinedColors.Length)
            {
                int index = i;
                colorButtons[i].onClick.AddListener(() => SelectColor(index));
                
                Image buttonImage = colorButtons[i].GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.color = predefinedColors[i];
                }
            }
        }
    }

    public void SetPencilMode()
    {
        isErasing = false;
        
        if (drawingScript != null)
        {
            drawingScript.SetDrawColor(currentColor);
        }
        
        UpdateButtonHighlight(pencilButton, eraserButton);
    }

    public void SetEraserMode()
    {
        isErasing = true;
        
        if (drawingScript != null)
        {
            drawingScript.SetDrawColor(eraserColor);
        }
        
        UpdateButtonHighlight(eraserButton, pencilButton);
    }

    public void ClearCanvas()
    {
        if (drawingScript != null)
            drawingScript.ClearCanvas();
    }

    public void SelectColor(int colorIndex)
    {
        if (colorIndex >= 0 && colorIndex < predefinedColors.Length)
        {
            currentColor = predefinedColors[colorIndex];
            
            if (!isErasing && drawingScript != null)
            {
                drawingScript.SetDrawColor(currentColor);
            }
            
            SetPencilMode();
        }
    }

    public void IncreaseSize()
    {
        currentSize = Mathf.Min(currentSize + sizeStep, maxSize);
        
        if (drawingScript != null)
        {
            drawingScript.SetCircleRadius(currentSize);
        }
        
        UpdateSizeDisplay();
    }

    public void DecreaseSize()
    {
        currentSize = Mathf.Max(currentSize - sizeStep, minSize);
        
        if (drawingScript != null)
        {
            drawingScript.SetCircleRadius(currentSize);
        }
        
        UpdateSizeDisplay();
    }

    private void UpdateSizeDisplay()
    {
        if (sizeDisplayText != null)
        {
            sizeDisplayText.text = currentSize.ToString("F0");
        }
    }

    private void UpdateButtonHighlight(Button activeButton, Button inactiveButton)
    {
        if (activeButton != null)
        {
            ColorBlock colors = activeButton.colors;
            colors.normalColor = new Color(0.7f, 0.9f, 1f);
            activeButton.colors = colors;
        }
        
        if (inactiveButton != null)
        {
            ColorBlock colors = inactiveButton.colors;
            colors.normalColor = Color.white;
            inactiveButton.colors = colors;
        }
    }
}
