using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputObjectUI : InputObject
{
    public Image closeUI;
    Image artwork;

    void Awake()
    { 
        artwork = GetComponent<Image>();
    }
    
    public override void Initialize(CardObject cardObject, bool isPredefined)
    {
        card = cardObject;
        this.isPredefined = isPredefined;
        artwork.sprite = card.artwork;
    }
    void LateUpdate()
    {
        if (questManager.isDeleteMode && !isPredefined)
        {
            closeUI.enabled = true;
        }
        else
        {
            closeUI.enabled = false;
        }
    }
    public void Remove()
    {
        Debug.Log("Interacted");
        if (questManager.isDeleteMode && !isPredefined) questManager.removedItem(gameObject);
    }
}
