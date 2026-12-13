using UnityEngine;

public class HealthBar : MonoBehaviour
{
    private const float WidthMultiplier = 1.8f;
    private const float HeightMultiplier = 1.75f;

    private static Sprite cachedUnitSprite;

    private Transform fillTransform;
    private float barWidth = 1f;

    public static HealthBar Create(Transform parent, float offsetY, float width, float height, Color fillColor)
    {
        float scaledWidth = width * WidthMultiplier;
        float scaledHeight = height * HeightMultiplier;

        GameObject barObj = new GameObject("HealthBar");
        barObj.transform.SetParent(parent, false);
        barObj.transform.localPosition = new Vector3(0f, offsetY, 0f);
        barObj.transform.localScale = Vector3.one;

        CreateLayer(
            barObj.transform,
            "Border",
            Vector3.zero,
            new Vector3(scaledWidth + 0.04f, scaledHeight + 0.03f, 1f),
            new Color(0.02f, 0.02f, 0.04f, 0.95f),
            21
        );

        CreateLayer(
            barObj.transform,
            "BG",
            Vector3.zero,
            new Vector3(scaledWidth, scaledHeight, 1f),
            new Color(0.12f, 0.12f, 0.15f, 0.92f),
            22
        );

        SpriteRenderer fillSr = CreateLayer(
            barObj.transform,
            "Fill",
            Vector3.zero,
            new Vector3(scaledWidth, scaledHeight, 1f),
            fillColor,
            23
        );

        HealthBar bar = barObj.AddComponent<HealthBar>();
        bar.fillTransform = fillSr.transform;
        bar.barWidth = scaledWidth;
        return bar;
    }

    public void SetHealth(float current, float max)
    {
        if (fillTransform == null) return;

        float safeMax = Mathf.Max(1f, max);
        float clampedCurrent = Mathf.Clamp(current, 0f, safeMax);
        float ratio = clampedCurrent / safeMax;

        float currentWidth = barWidth * ratio;
        fillTransform.localScale = new Vector3(currentWidth, fillTransform.localScale.y, 1f);
        fillTransform.localPosition = new Vector3(-(barWidth - currentWidth) * 0.5f, 0f, 0f);
    }

    private static SpriteRenderer CreateLayer(
        Transform parent,
        string layerName,
        Vector3 localPos,
        Vector3 scale,
        Color color,
        int sortingOrder
    )
    {
        GameObject obj = new GameObject(layerName);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;
        obj.transform.localScale = scale;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = GetUnitSprite();
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return sr;
    }

    private static Sprite GetUnitSprite()
    {
        if (cachedUnitSprite != null) return cachedUnitSprite;

        Texture2D tex = Texture2D.whiteTexture;
        cachedUnitSprite = Sprite.Create(
            tex,
            new Rect(0f, 0f, tex.width, tex.height),
            new Vector2(0.5f, 0.5f),
            tex.width
        );
        return cachedUnitSprite;
    }
}