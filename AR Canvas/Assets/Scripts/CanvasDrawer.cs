using UnityEngine;
using UnityEngine.UI;

public class CanvasDrawer : MonoBehaviour
{
    [Header("Texture Settings")]
    [SerializeField] private int textureWidth = 1024;
    [SerializeField] private int textureHeight = 1024;
    [SerializeField] private Color backgroundColor = Color.white;
    [SerializeField] private bool transparentBackground = false;
    
    [Header("UI Reference")]
    [SerializeField] private RawImage targetRawImage;
    
    private Texture2D drawTexture;
    private Color32[] pixels;
    private bool needsUpdate = false;
    
    public int TextureWidth => textureWidth;
    public int TextureHeight => textureHeight;
    public Texture2D DrawTexture => drawTexture;

    private void Start()
    {
        InitializeTexture();
    }

    private void InitializeTexture()
    {
        drawTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
        drawTexture.filterMode = FilterMode.Bilinear;
        
        pixels = new Color32[textureWidth * textureHeight];
        
        Color bgColor = backgroundColor;
        if (transparentBackground)
        {
            bgColor.a = 0;
        }
        
        Color32 bgColor32 = bgColor;
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = bgColor32;
        }
        
        drawTexture.SetPixels32(pixels);
        drawTexture.Apply();
        
        if (targetRawImage != null)
        {
            targetRawImage.texture = drawTexture;
        }
    }

    private void LateUpdate()
    {
        if (needsUpdate)
        {
            drawTexture.SetPixels32(pixels);
            drawTexture.Apply();
            needsUpdate = false;
        }
    }

    public void DrawCircle(Vector2 position, float radius, Color color)
    {
        int centerX = Mathf.RoundToInt(position.x);
        int centerY = Mathf.RoundToInt(position.y);
        int r = Mathf.RoundToInt(radius);
        
        Color32 drawColor = color;
        
        int minX = Mathf.Max(0, centerX - r);
        int maxX = Mathf.Min(textureWidth - 1, centerX + r);
        int minY = Mathf.Max(0, centerY - r);
        int maxY = Mathf.Min(textureHeight - 1, centerY + r);
        
        int radiusSquared = r * r;
        
        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                int dx = x - centerX;
                int dy = y - centerY;
                int distanceSquared = dx * dx + dy * dy;
                
                if (distanceSquared <= radiusSquared)
                {
                    int index = y * textureWidth + x;
                    if (index >= 0 && index < pixels.Length)
                    {
                        pixels[index] = drawColor;
                    }
                }
            }
        }
        
        needsUpdate = true;
    }

    public void ClearCanvas()
    {
        Color bgColor = backgroundColor;
        if (transparentBackground)
        {
            bgColor.a = 0;
        }
        
        Color32 bgColor32 = bgColor;
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = bgColor32;
        }
        
        // Apply immediately so the cleared texture is visible
        if (drawTexture != null)
        {
            drawTexture.SetPixels32(pixels);
            drawTexture.Apply();
            needsUpdate = false;
        }
        else
        {
            needsUpdate = true;
        }
        
        // If the RawImage was showing something else (e.g. generated image), show the canvas again
        if (targetRawImage != null)
            targetRawImage.texture = drawTexture;
    }

    public void SetPixel(Vector2 position, Color color)
    {
        int x = Mathf.RoundToInt(position.x);
        int y = Mathf.RoundToInt(position.y);
        
        if (x >= 0 && x < textureWidth && y >= 0 && y < textureHeight)
        {
            int index = y * textureWidth + x;
            pixels[index] = color;
            needsUpdate = true;
        }
    }

    public byte[] GetPngBytes()
    {
        if (drawTexture == null)
        {
            return null;
        }

        if (needsUpdate)
        {
            drawTexture.SetPixels32(pixels);
            drawTexture.Apply();
            needsUpdate = false;
        }

        return drawTexture.EncodeToPNG();
    }

    private void OnDestroy()
    {
        if (drawTexture != null)
        {
            Destroy(drawTexture);
        }
    }
}
