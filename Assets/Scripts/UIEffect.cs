using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIEffect : MonoBehaviour
{
    private sealed class ShakeBaseline
    {
        public StyleTranslate translate;
        public float xPx;
        public float yPx;
        public bool hasColor;
        public StyleColor color;
    }

    private static readonly Dictionary<VisualElement, ShakeBaseline> ShakeBaselines = new();

    public static void RestartShake(MonoBehaviour runner, VisualElement element, ref Coroutine runningCoroutine,
        float durationSeconds = 0.22f, float magnitudePx = 6f, float frequencyHz = 28f)
    {
        if (runner == null || element == null)
        {
            return;
        }

        ShakeBaseline baseline = GetOrCreateBaseline(element);

        if (runningCoroutine != null)
        {
            runner.StopCoroutine(runningCoroutine);
            runningCoroutine = null;
            RestoreBaseline(element, baseline);
        }

        runningCoroutine = runner.StartCoroutine(ShakeRoutine(element, durationSeconds, magnitudePx, frequencyHz, baseline));
    }

    public static void StopShake(MonoBehaviour runner, VisualElement element, ref Coroutine runningCoroutine)
    {
        if (runner == null || element == null)
        {
            runningCoroutine = null;
            return;
        }

        if (runningCoroutine != null)
        {
            runner.StopCoroutine(runningCoroutine);
            runningCoroutine = null;
        }

        if (ShakeBaselines.TryGetValue(element, out ShakeBaseline baseline))
        {
            RestoreBaseline(element, baseline);
            ShakeBaselines.Remove(element);
        }
    }

    private static IEnumerator ShakeRoutine(VisualElement element, float durationSeconds, float magnitudePx, float frequencyHz,
        ShakeBaseline baseline)
    {
        if (element == null || baseline == null)
        {
            yield break;
        }

        float safeDuration = Mathf.Max(0.01f, durationSeconds);
        float safeFrequency = Mathf.Max(0.0f, frequencyHz);
        float safeMagnitude = Mathf.Max(0.0f, magnitudePx);

        if (baseline.hasColor && element is TextElement textElement)
        {
            textElement.style.color = new StyleColor(Color.red);
        }

        float elapsed = 0f;
        while (elapsed < safeDuration && element != null)
        {
            float t = Mathf.Clamp01(elapsed / safeDuration);
            float damper = 1f - t;

            float angle = elapsed * safeFrequency * Mathf.PI * 2f;
            float offsetX = Mathf.Sin(angle) * safeMagnitude * damper;

            SetTranslatePixels(element, baseline.xPx + offsetX, baseline.yPx);

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (element != null)
        {
            RestoreBaseline(element, baseline);
        }

        if (element != null)
        {
            ShakeBaselines.Remove(element);
        }
    }

    private static ShakeBaseline GetOrCreateBaseline(VisualElement element)
    {
        if (element == null)
        {
            return null;
        }

        if (ShakeBaselines.TryGetValue(element, out ShakeBaseline existing))
        {
            return existing;
        }

        Translate translateValue = GetTranslateValue(element);
        var baseline = new ShakeBaseline
        {
            translate = element.style.translate,
            xPx = LengthToPixels(translateValue.x),
            yPx = LengthToPixels(translateValue.y),
        };

        if (element is TextElement textElement)
        {
            baseline.hasColor = true;
            baseline.color = textElement.style.color;
        }

        ShakeBaselines[element] = baseline;
        return baseline;
    }

    private static void RestoreBaseline(VisualElement element, ShakeBaseline baseline)
    {
        if (element == null || baseline == null)
        {
            return;
        }

        element.style.translate = baseline.translate;

        if (baseline.hasColor && element is TextElement textElement)
        {
            textElement.style.color = baseline.color;
        }
    }

    private static Translate GetTranslateValue(VisualElement element)
    {
        if (element == null)
        {
            return new Translate(new Length(0, LengthUnit.Pixel), new Length(0, LengthUnit.Pixel), 0);
        }

        StyleTranslate styleTranslate = element.style.translate;
        if (styleTranslate.keyword == StyleKeyword.Auto ||
            styleTranslate.keyword == StyleKeyword.Initial ||
            styleTranslate.keyword == StyleKeyword.Null)
        {
            return new Translate(new Length(0, LengthUnit.Pixel), new Length(0, LengthUnit.Pixel), 0);
        }

        return styleTranslate.value;
    }

    private static float LengthToPixels(Length length)
    {
        if (length.unit == LengthUnit.Pixel)
        {
            return length.value;
        }

        // Percent/em are layout-relative; avoid moving by unknown units.
        return 0f;
    }

    private static void SetTranslatePixels(VisualElement element, float xPx, float yPx)
    {
        if (element == null)
        {
            return;
        }

        element.style.translate = new Translate(
            new Length(xPx, LengthUnit.Pixel),
            new Length(yPx, LengthUnit.Pixel),
            0
        );
    }
}
