using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class WindowsAspectRatio : MonoBehaviour
{
    public int width = 540;
    public int height = 960;

    // Этот атрибут заставляет метод выполниться СРАЗУ при запуске игры, до загрузки сцен
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ForceWindowSize()
    {
#if !UNITY_EDITOR
        // Читаем настройки из PlayerPrefs или ставим дефолтные
        int w = 540;
        int h = 960;
        
        // Принудительно ставим оконный режим и нужное разрешение
        Screen.SetResolution(w, h, FullScreenMode.Windowed);
#endif
    }
}