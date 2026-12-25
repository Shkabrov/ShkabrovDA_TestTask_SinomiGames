using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Fungus;

public class NotificationManager : MonoBehaviour
{
    [Serializable]
    public class NotificationPair
    {
        public string ru;
        public string en;
    }

    public GameObject notificationPanel; // Сама панель
    public Text notificationText; // Текст внутри панели

    [Header("Язык и строки уведомлений")]
    public Flowchart flowchart; // Flowchart, где лежит переменная CurLang
    public List<NotificationPair> notifications = new List<NotificationPair>
{
    new NotificationPair { ru = "Черты изменены - интеллект повышен.", en = "Traits updated — Intelligence increased." },
    new NotificationPair { ru = "Курс изменён", en = "Course changed" },
    new NotificationPair { ru = "Время – непозволительная роскошь…", en = "Time is a luxury we can't afford…" },
    new NotificationPair { ru = "Черты изменены - решимость повышена.", en = "Traits updated — Determination increased." },
    new NotificationPair { ru = "Черты изменены - интеллект и харизма повышены", en = "Traits updated — Intelligence and Charisma increased" },
    new NotificationPair { ru = "Успех!", en = "Success!" },
    new NotificationPair { ru = "Неудача... Недостаточно интеллекта", en = "Failure... Not enough Intelligence" },
    new NotificationPair { ru = "Неудача... Недостаточно решимости", en = "Failure... Not enough Determination" },
    new NotificationPair { ru = "Отношения с Дареком изменены", en = "Relationship with Darek changed" },
    new NotificationPair { ru = "Путь низкой дедукции!", en = "Path of Low Deduction!" }
};

    [Header("Настройки анимации")]
    public float displayTime = 2.5f; // Сколько секунд панель висит на экране
    public float moveDuration = 1f; // Время выезда/заезда (в секундах)
    public float targetOffsetY = -300f; // На сколько пикселей сместится панель, чтобы выехать на экран

    private Coroutine currentCoroutine;
    private RectTransform panelRect;
    private Vector2 hiddenPosition;
    private Vector2 visiblePosition;

    void Awake()
    {
        panelRect = notificationPanel.GetComponent<RectTransform>();

        // 1. Запоминаем ту позицию, которую задали в редакторе (она будет "скрытой")
        hiddenPosition = panelRect.anchoredPosition;

        // 2. Вычисляем "видимую" позицию (смещаем по Y)
        visiblePosition = hiddenPosition + new Vector2(0, targetOffsetY);

        if (flowchart == null)
        {
            flowchart = FindObjectOfType<Flowchart>();
        }
    }

    // Этот метод вызывается из Fungus
    public void ShowNotification(string message)
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        string textToShow = GetTextForCurrentLanguage(message);
        currentCoroutine = StartCoroutine(ShowRoutine(textToShow));
    }

    private string GetTextForCurrentLanguage(string ruMessage)
    {
        if (flowchart == null)
        {
            flowchart = FindObjectOfType<Flowchart>();
        }

        string curLang = flowchart != null ? flowchart.GetStringVariable("curLang") : "";

        // Если текущий язык английский — ищем русскую строку и возвращаем английскую
        if (curLang == "English")
        {
            for (int i = 0; i < notifications.Count; i++)
            {
                if (notifications[i].ru == ruMessage && !string.IsNullOrEmpty(notifications[i].en))
                {
                    return notifications[i].en;
                }
            }
        }

        // Во всех остальных случаях возвращаем исходную строку
        return ruMessage;
    }

    private IEnumerator ShowRoutine(string message)
    {
        notificationText.text = message;

        // 1. Выезд на экран (из скрытой позиции в видимую) за 1 секунду
        yield return StartCoroutine(MovePanel(hiddenPosition, visiblePosition, moveDuration));

        // 2. Держим на экране 2.5 секунды
        yield return new WaitForSeconds(displayTime);

        // 3. Уезжает обратно за экран за 1 секунду
        yield return StartCoroutine(MovePanel(visiblePosition, hiddenPosition, moveDuration));
    }

    // Вспомогательный метод для плавного перемещения
    private IEnumerator MovePanel(Vector2 startPos, Vector2 endPos, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            panelRect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }
        panelRect.anchoredPosition = endPos; // Фиксируем конечную позицию
    }
}