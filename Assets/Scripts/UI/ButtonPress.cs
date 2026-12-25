using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ButtonPress : MonoBehaviour, IPointerUpHandler
{
    [Header("Настройки этажа")]
    public int floorNumber; // Номер этажа для кнопки

    [Header("Настройки визуала")]
    public Sprite normalSprite;
    public Sprite lightSprite;

    [Header("Ссылки")]
    public ElevatorManager elevatorManager; // Ссылка на скрипт лифта

    [SerializeField]
    private bool isPressed = false;
    private Image buttonImage;

    void Start()
    {
        buttonImage = GetComponent<Image>();
        if (normalSprite != null)
            buttonImage.sprite = normalSprite;
    }

        public void OnPointerUp(PointerEventData eventData)
    {
        if (!isPressed)
        {
            PressButton();
        }
    }

    public void PressButton()
    {
        if (isPressed) return;
        isPressed = true;

        // Меняем картинку
        if (normalSprite != null)
            buttonImage.sprite = normalSprite;

        // Передаем номер этажа в лифт
        if (elevatorManager != null)
        {
            elevatorManager.SelectFloor(floorNumber);
        }
    }

    public void ReleaseButton()
    {
        if (!isPressed) return;
        isPressed = false;

        if (lightSprite != null)
            buttonImage.sprite = lightSprite;
    }

    public void ChangeVisual(bool setNormalSprite)
    {
        if (buttonImage == null) return;

        if (setNormalSprite && normalSprite != null)
            buttonImage.sprite = normalSprite;
        else if (!setNormalSprite && lightSprite != null)
            buttonImage.sprite = lightSprite;
    }
}
