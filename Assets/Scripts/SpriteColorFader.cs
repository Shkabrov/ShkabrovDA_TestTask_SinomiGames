using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteColorFader : MonoBehaviour
{
    [Header("Настройки цвета в Инспекторе")]
    [Tooltip("Цвет, в который будет окрашиваться спрайт (по умолчанию темно-серый #2D2D2D)")]
    [SerializeField] private Color targetFadeColor = new Color(0.176f, 0.176f, 0.176f, 1f); // Это и есть #2D2D2D

    [Tooltip("Исходный цвет спрайта. Если оставить белым, скрипт возьмет цвет из SpriteRenderer при старте.")]
    [SerializeField] private Color originalColor = Color.white;

    [Tooltip("Брать исходный цвет автоматически из SpriteRenderer при запуске?")]
    [SerializeField] private bool autoGetOriginalColor = true;

    private SpriteRenderer spriteRenderer;
    private Coroutine activeRoutine;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Если включена авто-настройка, запоминаем текущий цвет спрайта
        if (autoGetOriginalColor)
        {
            originalColor = spriteRenderer.color;
        }
    }

    // ==========================================
    // Универсальный метод (если нужно передать цвет из кода)
    // ==========================================
    public void FadeToColor(Color targetColor, float duration)
    {
        if (spriteRenderer == null) return;

        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        if (duration <= 0f)
        {
            spriteRenderer.color = targetColor;
            return;
        }

        activeRoutine = StartCoroutine(FadeRoutine(targetColor, duration));
    }

    // ==========================================
    // 1. Затемнить спрайт (в цвет из инспектора)
    // ==========================================
    public void FadeToDark(float duration)
    {
        FadeToColor(targetFadeColor, duration);
    }

    // ==========================================
    // 2. Вернуть исходный цвет (из инспектора)
    // ==========================================
    public void FadeToOriginal(float duration)
    {
        FadeToColor(originalColor, duration);
    }

    private IEnumerator FadeRoutine(Color goal, float duration)
    {
        Color start = spriteRenderer.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            spriteRenderer.color = Color.Lerp(start, goal, t);
            yield return null;
        }

        spriteRenderer.color = goal;
        activeRoutine = null;
    }
}
