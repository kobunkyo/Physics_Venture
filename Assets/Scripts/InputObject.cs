using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputObject : MonoBehaviour
{
    public bool isPredefined = false;
    public QuestManager questManager;
    BoxCollider2D box;
    SpriteRenderer objectTexture;
    public InputActionReference inputActionInteract;
    public InputActionReference inputActionPosition;
    public SpriteRenderer spriteRenderer;
    public CardObject card;
    public GameObject overlay;
    public TMP_Text text;
    string hoverText = "";

    void Awake()
    {
        box = GetComponent<BoxCollider2D>();
        objectTexture = GetComponent<SpriteRenderer>();
        objectTexture.sprite = card.artwork;
        text.text = "";
    }

    public virtual void Initialize(CardObject cardObject, bool isPredefined)
    {
        card = cardObject;
        this.isPredefined = isPredefined;
        objectTexture.sprite = card.artwork;

        List<string> lines = new List<string>();
        if(cardObject.mass != 0) lines.Add(cardObject.mass.ToString() + " kg");
        if(cardObject.force != 0) lines.Add(cardObject.force.ToString() + " F");
        hoverText = string.Join(" ", lines);
    }

    void LateUpdate()
    {
        if(!isPredefined)
        {
            spriteRenderer.enabled = questManager.isDeleteMode;
            
            if(inputActionInteract != null && inputActionInteract.action.WasPressedThisFrame())
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(inputActionPosition.action.ReadValue<Vector2>());

                if(box.OverlapPoint(mousePos))
                {
                    if(questManager.isDeleteMode)
                    {
                        questManager.removedItem(gameObject);
                    }
                    else
                    {
                        questManager.SpawnDragItem(card);
                        questManager.hoverSelectedCard = null;
                        Destroy(gameObject);
                    }
                }
            }
        }
        else 
        {
            spriteRenderer.enabled = false;
        }
        overlay.transform.rotation = Quaternion.Euler(0f, 0f, -this.transform.rotation.z);

        if(!questManager.isStarted)
        {
            text.text = hoverText;
        }else{
            text.text = "";
        }
    }
}
