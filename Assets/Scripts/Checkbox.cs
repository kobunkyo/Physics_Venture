using UnityEngine;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(Image))]
public class Checkbox : MonoBehaviour
{
    [Header("State Sprites")]
    public Sprite spriteNull;
    public Sprite spriteFalse;
    public Sprite spriteTrue;
    private Image targetImage;
    public bool? startState = null;

    public bool? currentState { get; private set; }
    public Action<bool?> OnStateChanged;

    private void Start()
    {
        if (targetImage == null) 
            targetImage = GetComponent<Image>();

        SetState(startState);
    }

    private void UpdateSprite()
    {
        if (currentState == null)
            targetImage.sprite = spriteNull;
        else if (currentState == true)
            targetImage.sprite = spriteTrue;
        else
            targetImage.sprite = spriteFalse;
    }

    public void SetState(bool? newState)
    {
        currentState = newState;
        UpdateSprite();
        OnStateChanged?.Invoke(newState);
    }

    public void Toggle()
    {
        if (currentState == null)
            SetState(false);
        else if (currentState == false)
            SetState(true);
        else
            SetState(null);
    }
}
