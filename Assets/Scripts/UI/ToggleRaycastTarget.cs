using Fungus;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleRaycastTarget : MonoBehaviour
{
    [Tooltip("Корневой объект лога")]
    [SerializeField] private GameObject logRoot;

    // Порог, выше которого лог считается видимым
    private const float VisibleThreshold = 0.5f;

    /// <summary>
    /// Переключает alpha у CanvasGroup внутри лога
    /// и синхронизирует Raycast Target с новым состоянием.
    /// </summary>
    public void Toggle()
    {
        if (logRoot == null)
        {
            Debug.LogWarning("Log Root не назначен!");
            return;
        }

        // Ищем CanvasGroup на корне или среди дочерних объектов
        CanvasGroup canvasGroup = logRoot.GetComponentInChildren<CanvasGroup>(true);
        if (canvasGroup == null)
        {
            Debug.LogWarning("CanvasGroup не найден внутри лога!");
            return;
        }

        // 1. Переключаем alpha: если лог видим — скрываем, иначе показываем
        bool wasVisible = canvasGroup.alpha > VisibleThreshold;
        canvasGroup.alpha = wasVisible ? 0f : 1f;

        // 2. Синхронизируем Raycast Target с новым состоянием
        bool isNowVisible = !wasVisible;

        Graphic[] graphics = logRoot.GetComponentsInChildren<Graphic>(true);
        foreach (Graphic g in graphics)
        {
            g.raycastTarget = isNowVisible;
        }

        //Debug.Log($"Лог {(isNowVisible ? "открыт" : "закрыт")} → Alpha = {canvasGroup.alpha}, Raycast Target = {isNowVisible}");
    }
}
