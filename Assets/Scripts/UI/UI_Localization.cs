using UnityEngine;
using TMPro;

public class UI_Localization : MonoBehaviour
{
    public TextMeshProUGUI targetText;
    public string russianText = "Журнал";
    public string englishText = "Log";

    private GameObject titleLog;

    void Awake()
    {
        titleLog = GameObject.Find("TitleLog");

        if (titleLog == null)
        {
            Debug.LogWarning("Объект TitleLog на сцене не найден.");
        }
        else
        {
            targetText = titleLog.GetComponent<TextMeshProUGUI>();
        }
    }

    // Этот метод ты вызываешь из Фунгуса
    public void SetLanguage(string languageCode)
    {
        if (targetText == null) return;

        // Если Фунгус передал "English" — ставим английский текст
        if (languageCode == "English")
        {
            targetText.text = englishText;
        }
        // Во всех остальных случаях (Standard, Russian) — ставим русский
        else
        {
            targetText.text = russianText;
        }
    }
}