using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fungus;

public class FungusBlockLoop : MonoBehaviour
{
    [Header("Настройки Фангус")]
    [Tooltip("Flowchart, в котором находится блок")]
    [SerializeField] private Flowchart targetFlowchart;

    [Tooltip("Точное имя блока, который нужно вызывать")]
    [SerializeField] private string blockName = "LoopBlock";

    [Header("Настройки таймера")]
    [Tooltip("Как часто вызывать блок (в секундах)")]
    [SerializeField] private float interval = 1.0f;

    private Coroutine loopRoutine;
    private bool isLooping = false;

    // Метод, который вы будете вызывать из Fungus (без параметров)
    public void StartLoop()
    {
        // Если цикл уже запущен, не запускаем второй
        if (isLooping) return;

        // Если Flowchart не назначен, ищем его на сцене
        if (targetFlowchart == null)
        {
            targetFlowchart = FindObjectOfType<Flowchart>();
        }

        if (targetFlowchart == null)
        {
            Debug.LogError("[FungusBlockLoop] Flowchart не найден на сцене!");
            return;
        }

        // Проверка: существует ли блок с таким именем
        if (targetFlowchart.FindBlock(blockName) == null)
        {
            Debug.LogError($"[FungusBlockLoop] Блок с именем '{blockName}' не найден в Flowchart '{targetFlowchart.name}'!");
            return;
        }

        // Запускаем цикл
        isLooping = true;
        loopRoutine = StartCoroutine(LoopRoutine());
        Debug.Log($"[FungusBlockLoop] Цикл для блока '{blockName}' запущен.");
    }

    // Метод для остановки цикла (вызывается из Fungus)
    public void StopLoop()
    {
        if (loopRoutine != null)
        {
            StopCoroutine(loopRoutine);
            loopRoutine = null;
            Debug.Log("[FungusBlockLoop] Цикл остановлен.");
        }
        isLooping = false;
    }

    private IEnumerator LoopRoutine()
    {
        while (isLooping)
        {
            // Выполняем блок в параллельном режиме (не блокируя основной сценарий)
            targetFlowchart.ExecuteBlock(blockName);

            // Ждем заданное время перед следующим вызовом
            yield return new WaitForSeconds(interval);
        }
    }
}
