using UnityEngine;
using UnityEngine.UI;

public class CanvaCode : MonoBehaviour
{
    public GameObject brushPrefab;
    public RectTransform canvasRect;
    public float brushSize = 20f;
    public float colorChangeSpeed = 0.1f;
    private float hue;

    private int brushCount = 0;  // Count how many brushes created

    void Update()
    {
        hue += Time.deltaTime * colorChangeSpeed;
        if (hue > 1f) hue -= 1f;
        Color currentColor = Color.HSVToRGB(hue, 1f, 1f);

        Vector2 pos;

        if (Input.touchCount > 0)
            pos = Input.GetTouch(0).position;
        else
            pos = Input.mousePosition;

        if (Input.GetMouseButton(0) || Input.touchCount > 0)
        {
            GameObject brushMark = Instantiate(brushPrefab, canvasRect);
            RectTransform rt = brushMark.GetComponent<RectTransform>();

            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, pos, null, out localPoint);

            // Add offset along Y axis proportional to brushCount
            float offsetY = brushCount * 200f;  // Adjust 10f for spacing as needed
            rt.localPosition = localPoint + new Vector2(0, offsetY);

            rt.sizeDelta = new Vector2(brushSize, brushSize);

            Image img = brushMark.GetComponent<Image>();
            img.color = currentColor;

            brushCount++;  // Increment count for next brush
        }
    }
}