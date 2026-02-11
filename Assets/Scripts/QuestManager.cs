using System;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestManager", menuName = "Game/QuestManager")]
public class QuestManager : ScriptableObject
{
    public Action<GameObject> onRemoveHandler;
    public bool isDeleteMode = false;
    public bool isStarted = false;
    public bool isDragging = false;
    public GameObject hoverSelectedCard;

    public void SpawnItem(CardObject card, bool isPredefined = false, Vector2? position = null)
    {
        if(card.objectPosition == CardObject.ObjectPosition.CartPosition)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/InputObject");
            if(prefab == null) return;
            // Base position
            float baseX = 0.5f;
            float baseY = 3f;

            // Random offset 1
            float offsetX = UnityEngine.Random.Range(-1f, 1f);
            float offsetY = UnityEngine.Random.Range(-1f, 1f);

            Vector2 spawnPos = position ?? new Vector2(baseX + offsetX, baseY + offsetY);

            // Instantiate
            GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);
            obj.GetComponent<InputObject>().Initialize(card, isPredefined);
        }else if(card.objectPosition == CardObject.ObjectPosition.PusherPosition)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/InputHoverObject");
            GameObject container = GameObject.FindGameObjectWithTag("PusherContainer");
            if(prefab == null || container == null) return;
            GameObject obj = Instantiate(prefab, container.transform.position, Quaternion.identity, container.transform);
            obj.GetComponent<InputObjectUI>().Initialize(card, isPredefined); 
        }else if(card.objectPosition == CardObject.ObjectPosition.FloorPosition)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/InputHoverObject");
            GameObject container = GameObject.FindGameObjectWithTag("FloorContainer");
            if(prefab == null || container == null) return;
            GameObject obj = Instantiate(prefab, container.transform.position, Quaternion.identity, container.transform);
            obj.GetComponent<InputObjectUI>().Initialize(card, isPredefined); 
        }
    }

    public void SpawnDragItem(CardObject card)
    {
        GameObject HoverCanvas = GameObject.FindGameObjectWithTag("HoverObjectCanvas");
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/HoverObject");
        if(prefab == null) return;
        GameObject obj = Instantiate(prefab, Vector3.zero, Quaternion.identity, HoverCanvas.transform);
        obj.GetComponent<HoverObject>().Initialize(card, false); 
        isDragging = true;
    }

    public void removedItem(GameObject obj)
    {
        onRemoveHandler?.Invoke(obj);
    }
}
