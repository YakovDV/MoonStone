using UnityEngine;

public static class Easing
{
    public static float Linear(float t)
    {
        return Mathf.Clamp01(t);
    }

    public static float SmoothStep(float t)
    {
        return Mathf.SmoothStep(0f, 1f, t);
    }

    public static float InQuad(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t;
    }

    public static float OutQuad(float t)
    {
        t = Mathf.Clamp01(t);
        return t * (2f - t);
    }

    public static float InOutQuad(float t)
    {
        t = Mathf.Clamp01(t);

        if (t < 0.5f)
            return 2f * t * t;

        float inverse = 1f - t;
        return 1f - 2f * inverse * inverse;
    }

    public static float InCubic(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * t;
    }
    public static float OutCubic(float t)
    {
        float inverse = 1f - Mathf.Clamp01(t);
        return 1f - inverse * inverse * inverse;
    }

    public static float InOutCubic(float t)
    {
        t = Mathf.Clamp01(t);

        if (t < 0.5f)
            return 4f * t * t * t;

        float inverse = 1f - t;
        return 1f - 4f * inverse * inverse * inverse;
    }
}