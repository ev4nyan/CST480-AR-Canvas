using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class GptImageGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasDrawer sourceCanvas;
    [SerializeField] private RawImage outputImage;
    [SerializeField] private Text statusText;

    [Header("OpenAI Settings")]
    [SerializeField] private string apiKey = "";
    [Tooltip("Edits = image + prompt. Generations = prompt only (used when canvas is empty).")]
    [SerializeField] private string editsEndpoint = "https://api.openai.com/v1/images/edits";
    [SerializeField] private string generationsEndpoint = "https://api.openai.com/v1/images/generations";
    [SerializeField] private string model = "dall-e-2";

    [Header("Prompts")]
    [TextArea]
    [SerializeField] private string drawingPrompt =
        "Turn this sketch into a detailed realistic painting.";

    [SerializeField] private string blankPrompt =
        "Create a beautiful random artistic drawing.";

    [Header("Image Settings")]
    [SerializeField] private string size = "1024x1024";

    [Header("Save Settings")]
    [SerializeField] private bool saveImage = true;
    [SerializeField] private string saveFolder = "GeneratedImages";

    [Serializable]
    private class ImageData
    {
        public string b64_json;
    }

    [Serializable]
    private class ImageResponse
    {
        public ImageData[] data;
    }

    public void OnGenerateButtonPressed()
    {
        StartCoroutine(GenerateImageCoroutine());
    }

    IEnumerator GenerateImageCoroutine()
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogError("OpenAI API key is not set. Set it in the Inspector on GptImageGenerator.");
            if (statusText != null) statusText.text = "API key missing.";
            yield break;
        }

        if (statusText != null)
            statusText.text = "Generating...";

        byte[] imageBytes = sourceCanvas.GetPngBytes();

        if (imageBytes == null || imageBytes.Length == 0)
        {
            Debug.LogError("Canvas returned no image.");
            yield break;
        }

        bool canvasEmpty = IsCanvasEmpty(imageBytes);

        string prompt = canvasEmpty ? blankPrompt : drawingPrompt;

        Debug.Log("Using prompt: " + prompt);

        UnityWebRequest request;

        if (canvasEmpty)
        {
            // Generations API: prompt only, JSON body (no image)
            string body = "{\"model\":\"" + EscapeJson(model) + "\",\"prompt\":\"" + EscapeJson(prompt) + "\",\"size\":\"" + size + "\",\"response_format\":\"b64_json\",\"n\":1}";
            byte[] bodyRaw = Encoding.UTF8.GetBytes(body);
            request = new UnityWebRequest(generationsEndpoint, "POST");
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + apiKey);
            Debug.Log("Calling Generations API (no image): " + generationsEndpoint);
        }
        else
        {
            // Edits API: image + prompt, form
            WWWForm form = new WWWForm();
            form.AddField("model", model);
            form.AddField("prompt", prompt);
            form.AddField("size", size);
            form.AddField("response_format", "b64_json");
            form.AddBinaryData("image", imageBytes, "image.png", "image/png");
            request = UnityWebRequest.Post(editsEndpoint, form);
            request.SetRequestHeader("Authorization", "Bearer " + apiKey);
            Debug.Log("Calling Edits API (with image): " + editsEndpoint);
        }

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Request failed: " + request.error);
            if (request.downloadHandler != null && !string.IsNullOrEmpty(request.downloadHandler.text))
                Debug.LogError(request.downloadHandler.text);
            if (statusText != null)
                statusText.text = "Generation failed";
            yield break;
        }

        string json = request.downloadHandler.text;

        ImageResponse response = JsonUtility.FromJson<ImageResponse>(json);

        if (response == null || response.data == null || response.data.Length == 0)
        {
            Debug.LogError("No image returned from API.");
            yield break;
        }

        byte[] generatedBytes =
            Convert.FromBase64String(response.data[0].b64_json);

        Texture2D tex = new Texture2D(2, 2);

        tex.LoadImage(generatedBytes);

        outputImage.texture = tex;

        if (saveImage)
            SaveImage(tex);

        if (statusText != null)
            statusText.text = "Generation complete.";
    }

    bool IsCanvasEmpty(byte[] pngBytes)
    {
        Texture2D t = new Texture2D(2, 2);

        t.LoadImage(pngBytes);

        Color32[] pixels = t.GetPixels32();

        Color32 first = pixels[0];

        for (int i = 1; i < pixels.Length; i++)
        {
            if (!pixels[i].Equals(first))
            {
                DestroyImmediate(t);
                return false;
            }
        }

        DestroyImmediate(t);
        return true;
    }

    void SaveImage(Texture2D tex)
    {
        try
        {
            string path = Path.Combine(Application.dataPath, saveFolder);

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            string filename =
                "Generated_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";

            string fullPath = Path.Combine(path, filename);

            File.WriteAllBytes(fullPath, tex.EncodeToPNG());

            Debug.Log("Saved image to: " + fullPath);
        }
        catch (Exception e)
        {
            Debug.LogError("Failed saving image: " + e.Message);
        }
    }

    static string EscapeJson(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
    }
}