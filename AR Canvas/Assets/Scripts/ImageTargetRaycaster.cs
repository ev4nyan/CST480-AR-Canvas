using UnityEngine;
using Vuforia;

public class ImageTargetRaycaster : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ObserverBehaviour imageTarget;
    [SerializeField] private Transform raycastOrigin;
    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private CanvasDrawer canvasDrawer;
    
    [Header("Raycast Settings")]
    [SerializeField] private float raycastDistance = 10f;
    [SerializeField] private LayerMask canvasLayer;
    
    [Header("Drawing Settings")]
    [SerializeField] private float circleRadius = 10f;
    [SerializeField] private Color drawColor = Color.red;
    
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
        
        if (raycastOrigin == null)
        {
            raycastOrigin = transform;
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
            PerformRaycast();
        }
    }

    private void PerformRaycast()
    {
        Ray ray = new Ray(raycastOrigin.position, raycastOrigin.forward);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, raycastDistance, canvasLayer))
        {
            if (hit.collider.gameObject == targetCanvas.gameObject || 
                hit.collider.transform.IsChildOf(targetCanvas.transform))
            {
                Vector2 localPoint;
                RectTransform canvasRect = targetCanvas.GetComponent<RectTransform>();
                
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect, 
                    Camera.main.WorldToScreenPoint(hit.point), 
                    targetCanvas.worldCamera, 
                    out localPoint))
                {
                    Vector2 textureCoord = ConvertToTextureCoordinates(localPoint, canvasRect);
                    
                    if (canvasDrawer != null)
                    {
                        canvasDrawer.DrawCircle(textureCoord, circleRadius, drawColor);
                    }
                }
            }
        }
    }

    private Vector2 ConvertToTextureCoordinates(Vector2 localPoint, RectTransform canvasRect)
    {
        float width = canvasRect.rect.width;
        float height = canvasRect.rect.height;
        
        float x = localPoint.x + width / 2f;
        float y = localPoint.y + height / 2f;
        
        return new Vector2(x, y);
    }

    private void OnDrawGizmos()
    {
        if (raycastOrigin != null && isTracking)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(raycastOrigin.position, raycastOrigin.forward * raycastDistance);
        }
    }
}
