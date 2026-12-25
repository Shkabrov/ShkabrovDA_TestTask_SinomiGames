using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShakeController : MonoBehaviour
{
    [SerializeField]
    Transform cameraTransform; // Ссылка на камеру (можно оставить пустой)

    [Header("Настройки тряски")]
    public float shakeMagnitude = 0.05f;
    public float shakeInterval = 1.0f;
    public float shakeDuration = 0.2f;

    private Vector3 originalPosition;
    private bool isShaking = false;
    private Coroutine shakeCoroutine;

    void Awake()
    {
        // 1. Если камера не назначена вручную, ищем её
        if (cameraTransform == null)
        {
            if (Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
            else
            {
                // Если Camera.main пустая, ищем любую камеру на сцене
                Camera anyCamera = FindObjectOfType<Camera>();
                if (anyCamera != null) cameraTransform = anyCamera.transform;
            }
        }

        // 2. Запоминаем изначальную позицию камеры
        if (cameraTransform != null)
        {
            originalPosition = cameraTransform.localPosition;
        }
        else
        {
            Debug.LogWarning("ShakeController: Камера не найдена! Тряска не будет работать.");
        }
    }

    public void StartShaking() // Вызов из Fungus
    {
        if (isShaking || cameraTransform == null) return;
        
        // Обновляем базовую позицию перед стартом цикла тряски
        originalPosition = cameraTransform.localPosition;

        isShaking = true;
        shakeCoroutine = StartCoroutine(ShakeLoop());
    }

    public void StopShaking() // Вызов из Fungus
    {
        isShaking = false;
        if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
        if (cameraTransform != null) cameraTransform.localPosition = originalPosition;
    }

    private IEnumerator ShakeLoop()
    {
        while (isShaking)
        {
            yield return StartCoroutine(DoShake());
            float waitTime = shakeInterval - shakeDuration;
            if (waitTime > 0) yield return new WaitForSeconds(waitTime);
        }
    }

    private IEnumerator DoShake()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float offsetX = Random.Range(-shakeMagnitude, shakeMagnitude);
            float offsetY = Random.Range(-shakeMagnitude, shakeMagnitude);
            cameraTransform.localPosition = originalPosition + new Vector3(offsetX, offsetY, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        cameraTransform.localPosition = originalPosition;
    }
}
