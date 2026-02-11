using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardTemplate : MonoBehaviour, IPointerDownHandler, IPointerClickHandler
{
    public CardObject card;
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public Image artworkImage;
    public QuestManager questManager;

    public void Start()
    {
        Initialize(card); 
    }
    public void Initialize(CardObject cardBuffer)
    {
        card = cardBuffer;
        titleText.text = card.itemName;
        artworkImage.sprite = card.artwork;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(card.objectPosition == CardObject.ObjectPosition.CartPosition) Execute();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(card.objectPosition != CardObject.ObjectPosition.CartPosition) Execute();
    }

    void Execute()
    {
        GameObject prefabSound = Resources.Load<GameObject>("Prefabs/Utility/ClickSound");
        Instantiate(prefabSound, transform.position, Quaternion.identity);
        
        if(card.objectPosition == CardObject.ObjectPosition.CartPosition)
        {
            questManager.SpawnDragItem(card);
            questManager.hoverSelectedCard = gameObject;
        }
        else
        {
            questManager.SpawnItem(card, false);
            Destroy(gameObject);
        }
    }
}
