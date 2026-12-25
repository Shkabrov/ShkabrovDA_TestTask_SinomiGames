using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Fungus;

public class ElevatorManager : MonoBehaviour
{
    [Header("UI и Компоненты")]
    public TextMeshProUGUI displayText;
    public CanvasGroup buttonsCanvasGroup;

    [Header("Массив кнопок")]
    public ButtonPress[] allButtons;

    [Header("Настройки лифта")]
    public int currentFloor = 1;

    [Header("Fungus (Сюжет)")]
    public Flowchart flowchart;

    //Переменная для Fungus если выбирается текущий этаж
    private int curFloor = 0;

    void Awake()
    {
        if (allButtons == null || allButtons.Length == 0)
            allButtons = FindObjectsOfType<ButtonPress>();
    }

    public void SelectFloor(int targetFloor)
    {
        // 1. Блокируем кнопки (вызов отдельного метода)
        LockButtonsRaycasts();

        // 2. Обновляем табло
        if (targetFloor == currentFloor)
        {
            UpdateDisplay(targetFloor, "=");
            CallFangus(curFloor);
            return;
        }

        if (targetFloor > currentFloor)
            UpdateDisplay(targetFloor, "▲");
        else
            UpdateDisplay(targetFloor, "▼");

        // 3. Вычисляем разницу между этажами
        float floorDifference = targetFloor - currentFloor;

        // 4. Записываем разницу в переменную Фангуса
        if (flowchart != null)
        {
            // Ищем переменную по имени и меняем её значение
            flowchart.SetFloatVariable("floorDiff", floorDifference);
            flowchart.SetIntegerVariable("curFloor", targetFloor);
            
            float floorTime;

            if (Mathf.Abs(floorDifference) * 3 > 6)
                floorTime = 6f;
            else
                floorTime = Mathf.Abs(floorDifference) * 3;

            flowchart.SetFloatVariable("floorTime", floorTime);
        }

        // 5. Обновляем текущий этаж
        currentFloor = targetFloor;

        // 6. Вызываем Fungus
        CallFangus(targetFloor);
    }

    private void CallFangus(int targetFloor)
    {
        // Запускаем Fungus
        if (flowchart != null)
        {
            string blockName = "Этаж" + targetFloor;

            if (flowchart.HasBlock(blockName))
            {
                flowchart.ExecuteBlock(blockName);
            }
            else
            {
                Debug.LogWarning("В Fungus нет блока с именем: " + blockName);
            }
        }
    }

    private void UpdateDisplay(int floor, string arrowSymbol)
    {
        displayText.text = $"{floor} {arrowSymbol}";
    }

    public void UpdateDisplay(int floor)
    {
        displayText.text = $"{floor}";
    }

    // --- ПУБЛИЧНЫЕ МЕТОДЫ ДЛЯ FUNGUS ---

    // Вызывать из Fungus через Call Method, когда нужно заблокировать
    public void LockButtonsRaycasts()
    {
        if (buttonsCanvasGroup != null)
            buttonsCanvasGroup.blocksRaycasts = false;
    }

    // Вызывать из Fungus через Call Method в конце диалога
    public void UnlockButtonsRaycasts()
    {
        if (buttonsCanvasGroup != null)
            buttonsCanvasGroup.blocksRaycasts = true;
    }

    // Вызывать из Fungus через Call Method, когда нужно погасить свет
    public void ReleaseAllButtons()
    {
        if (allButtons == null || allButtons.Length == 0) return;

        foreach (ButtonPress btn in allButtons)
        {
            if (btn != null)
                btn.ReleaseButton();
        }
    }

    // Включает картинку "нажатой" кнопки для ВСЕХ кнопок
    public void VisualNormalAllButtons()
    {
        if (allButtons == null || allButtons.Length == 0) return;

        foreach (ButtonPress btn in allButtons)
        {
            if (btn != null)
                btn.ChangeVisual(true); // Передаем true - включаем нормальную
        }
    }

    // Возвращает обычную картинку для ВСЕХ кнопок
    public void VisualLightAllButtons()
    {
        if (allButtons == null || allButtons.Length == 0) return;

        foreach (ButtonPress btn in allButtons)
        {
            if (btn != null)
                btn.ChangeVisual(false); // Передаем false - включаем подсвеченную
        }
    }
}
