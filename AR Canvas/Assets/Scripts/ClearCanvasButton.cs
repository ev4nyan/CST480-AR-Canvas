using UnityEngine;
using UnityEngine.UI;

public class ClearCanvasButton : MonoBehaviour
{
    [SerializeField] private Button clearButton;
    [SerializeField] private CanvasDrawer canvasDrawer;

    private void Start()
    {
        if (clearButton == null)
            clearButton = GetComponent<Button>();
        if (clearButton == null)
            clearButton = GetComponentInChildren<Button>(true);

        if (canvasDrawer == null)
            canvasDrawer = FindObjectOfType<CanvasDrawer>(true);

        if (clearButton != null && canvasDrawer != null)
        {
            clearButton.onClick.AddListener(OnClearClicked);
            Debug.Log("ClearCanvasButton: Clear button wired to canvas.");
        }
        else
        {
            if (clearButton == null)
                Debug.LogError("ClearCanvasButton: No Button found. Assign Clear Button in the Inspector or add this script to the same GameObject as the Button.");
            if (canvasDrawer == null)
                Debug.LogError("ClearCanvasButton: No CanvasDrawer found. Assign Canvas Drawer in the Inspector (drag the object that has the Canvas Drawer component).");
        }
    }

    private void OnClearClicked()
    {
        if (canvasDrawer != null)
        {
            canvasDrawer.ClearCanvas();
            Debug.Log("ClearCanvasButton: Canvas cleared.");
        }
    }
}
