using Fungus;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveObjectToPoint : MonoBehaviour
{
    [Header("Fungus (Сюжет)")]
    public Flowchart flowchart;

    [Tooltip("Объект, который нужно переместить (если пусто, берется этот же объект)")]
    [SerializeField] private Transform targetObject;

    [Tooltip("Смещение по оси Y.")]
    [SerializeField] private float offsetY = -3f;
    [SerializeField] private float delDifFloor = -0.5f;

    private Coroutine moveCoroutine;

    void Awake()
    {
        if (targetObject == null)
            targetObject = this.transform;
    }

    /// <summary>
    /// Метод для вызова из Fungus. Время задается параметром, а конечная точка - в инспекторе.
    /// </summary>
    public void Move(float duration)
    {
        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        moveCoroutine = StartCoroutine(MoveRoutine(duration));
    }

    /// <summary>
    /// Метод для вызова из Fungus. Время задается параметром, а конечная точка - в инспекторе.
    /// </summary>
    public void MoveFree(float duration)
    {
        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        offsetY = delDifFloor*flowchart.GetFloatVariable("floorDiff");

        moveCoroutine = StartCoroutine(MoveRoutine(duration));
    }

    private IEnumerator MoveRoutine(float duration)
    {
        if (targetObject == null) yield break;

        Vector3 startPos = targetObject.position;
        Vector3 endPos;
            
        // Иначе используем смещение по Y
        endPos = new Vector3(startPos.x, startPos.y + offsetY, startPos.z);

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            // Плавный старт и стоп (SmoothStep)
            t = Mathf.SmoothStep(0f, 1f, t);

            targetObject.position = Vector3.Lerp(startPos, endPos, t);

            yield return null;
        }

        targetObject.position = endPos;
        moveCoroutine = null;
    }
}
