using UnityEngine;
using Vuforia;

public class StylusToScreenDrawing : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ObserverBehaviour imageTarget;
    [SerializeField] private Transform stylusTransform;
    [SerializeField] private RectTransform canvasRectTransform;
    [SerializeField] private CanvasDrawer canvasDrawer;
    [SerializeField] private Camera arCamera;
    
    [Header("Drawing Settings")]
    [SerializeField] private float circleRadius = 10f;
    [SerializeField] private Color drawColor = Color.red;
    
    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;
    
    [Header("Performance")]
    [SerializeField] private float targetFPS = 15f;
    
    private float timeSinceLastUpdate = 0f;
    private float updateInterval;
    private bool isTracking = false;

    private void Start()
    {
        updateInterval = 1f / targetFPS;
        
        if (imageTarget != null)
        {
            imageTarget.OnTargetStatusChanged += OnTargetStatusChanged;
        }
        
        if (arCamera == null)
        {
            arCamera = Camera.main;
        }
    }

    private void OnDestroy()
    {
        if (imageTarget != null)
        {
            imageTarget.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        isTracking = targetStatus.Status == Status.TRACKED || 
                     targetStatus.Status == Status.EXTENDED_TRACKED;
    }

    private void Update()
    {
        if (!isTracking)
            return;
        
        timeSinceLastUpdate += Time.deltaTime;
        
        if (timeSinceLastUpdate >= updateInterval)
        {
            timeSinceLastUpdate = 0f;
            HandleInput();
        }
    }

    private void HandleInput()
    {
        if (stylusTransform == null || canvasDrawer == null || canvasRectTransform == null || arCamera == null)
            return;
        
        Vector3 stylusScreenPos = arCamera.WorldToScreenPoint(stylusTransform.position);
        
        if (enableDebugLogs)
        {
            Debug.Log($"Stylus World Pos: {stylusTransform.position}, Screen Pos: {stylusScreenPos}");
        }
        
        if (stylusScreenPos.z > 0)
        {
            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRectTransform, 
                stylusScreenPos, 
                null,
                out localPoint))
            {
                Vector2 textureCoord = ConvertToTextureCoordinates(localPoint, canvasRectTransform);
                
                if (enableDebugLogs)
                {
                    Debug.Log($"Local Point: {localPoint}, Texture Coord: {textureCoord}, Canvas Size: {canvasRectTransform.rect.size}");
                }
                
                canvasDrawer.DrawCircle(textureCoord, circleRadius, drawColor);
            }
        }
    }

    private Vector2 ConvertToTextureCoordinates(Vector2 localPoint, RectTransform canvasRect)
    {
        float canvasWidth = canvasRect.rect.width;
        float canvasHeight = canvasRect.rect.height;
        
        float normalizedX = (localPoint.x + canvasWidth / 2f) / canvasWidth;
        float normalizedY = (localPoint.y + canvasHeight / 2f) / canvasHeight;
        
        float textureX = normalizedX * canvasDrawer.TextureWidth;
        float textureY = normalizedY * canvasDrawer.TextureHeight;
        
        return new Vector2(textureX, textureY);
    }

    private void OnDrawGizmos()
    {
        if (stylusTransform != null && isTracking)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(stylusTransform.position, 0.01f);
        }
    }
    
    public void SetDrawColor(Color color)
    {
        drawColor = color;
    }
    
    public void SetCircleRadius(float radius)
    {
        circleRadius = Mathf.Max(1f, radius);
    }
    
    public Color GetDrawColor()
    {
        return drawColor;
    }
    
    public float GetCircleRadius()
    {
        return circleRadius;
    }

    public void ClearCanvas()
    {
        if (canvasDrawer != null)
            canvasDrawer.ClearCanvas();
    }
}
