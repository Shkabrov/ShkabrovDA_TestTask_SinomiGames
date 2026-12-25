using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] private Image fadeImage;

    private Coroutine activeRoutine;

    public void FadeTo(Color targetColor, float targetAlpha, float duration)
    {
        if (fadeImage == null) return;

        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        Color goal = new Color(targetColor.r, targetColor.g, targetColor.b, targetAlpha);

        if (duration <= 0f)
        {
            fadeImage.color = goal;
            return;
        }

        activeRoutine = StartCoroutine(FadeRoutine(goal, duration));
    }

    // 1. Затухание в черный
    public void FadeToBlack(float duration) => FadeTo(Color.black, 1f, duration);

    // 2. Затухание в белый
    public void FadeToWhite(float duration) => FadeTo(Color.white, 0.7f, duration);

    // 3. Возврат к прозрачности (берет текущий цвет и делает его прозрачным)
    public void FadeToClear(float duration)
    {
        if (fadeImage == null) return;

        // Берем текущий цвет картинки (RGB) и передаем его, но с альфой 0
        Color currentColor = fadeImage.color;
        FadeTo(currentColor, 0f, duration);
    }

    private IEnumerator FadeRoutine(Color goal, float duration)
    {
        Color start = fadeImage.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = Color.Lerp(start, goal, t);
            yield return null;
        }

        fadeImage.color = goal;
        activeRoutine = null;
    }
}
