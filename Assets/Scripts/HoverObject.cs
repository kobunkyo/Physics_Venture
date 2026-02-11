using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HoverObject : MonoBehaviour
{
    public bool isPredefined = false;
    public QuestManager questManager;
    Image image;
    public InputActionReference inputActionInteract;
    public InputActionReference inputActionPosition;
    public CardObject card;
    RectTransform rect;

    void Awake()
    {
        image = GetComponent<Image>();
        rect = GetComponent<RectTransform>();
        image.sprite = card.artwork;
        UpdatePosition();
    }

    public virtual void Initialize(CardObject cardObject, bool isPredefined)
    {
        card = cardObject;
        this.isPredefined = isPredefined;
        image.sprite = card.artwork;
    }

    void Update()
    {
        UpdatePosition();
        if (inputActionInteract != null && inputActionInteract.action.WasReleasedThisFrame())
        {
            GameObject prefabSound = Resources.Load<GameObject>("Prefabs/Utility/ClickSound");
            Instantiate(prefabSound, transform.position, Quaternion.identity);
             
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(inputActionPosition.action.ReadValue<Vector2>());
            Collider2D[] hit = Physics2D.OverlapPointAll(worldPos);
            bool correct_place = false;
            if (hit != null)
            {
                foreach(Collider2D col in hit)
                {
                    if(col.gameObject.GetComponent<InputArea>() != null)
                    {
                        correct_place = col.gameObject.GetComponent<InputArea>().areaEnabled;
                        if(correct_place) break;
                    }
                }   
            }

            if (correct_place)
            {
                questManager.SpawnItem(card, false, worldPos);
                if(questManager.hoverSelectedCard != null) Destroy(questManager.hoverSelectedCard);
                Destroy(gameObject);
            }
            else
            {
                if(questManager.hoverSelectedCard == null) questManager.removedItem(gameObject);
                Destroy(gameObject);
            }
            
            questManager.isDragging = false;
        }
    }
    void UpdatePosition()
    {
        Vector2 uiPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect.parent as RectTransform,
            inputActionPosition.action.ReadValue<Vector2>(),
            Camera.main,
            out uiPos
        );

        rect.anchoredPosition = uiPos;
    }
}
