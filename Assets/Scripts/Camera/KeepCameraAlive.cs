using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepCameraAlive : MonoBehaviour
{
    private static KeepCameraAlive instance;

    void Awake()
    {
        // 1. Проверяем, есть ли уже живая камера (если мы загрузили новую сцену)
        if (instance != null && instance != this)
        {
            // Если дубликат, уничтожаем его и выходим
            Destroy(gameObject);
            return;
        }

        // 2. Запоминаем текущую камеру как единственную активную
        instance = this;

        // 3. Говорим Unity: "Не удаляй этот объект при загрузке сцены"
        DontDestroyOnLoad(gameObject);
    }
}
