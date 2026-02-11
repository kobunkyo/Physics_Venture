using UnityEngine;

public class InputArea : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    public QuestManager questManager;
    BoxCollider2D boxCollider;
    public bool centerObject = false;
    public bool freezeObject = false;
    public GameObject parentContainer;
    public int maxObjects = 0;
    public bool areaEnabled = true;

    public int predefinedIndex = -1;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        spriteRenderer.enabled = questManager.isDragging && areaEnabled;
        if(maxObjects > 0)
        {
            
            Vector2 center = boxCollider.bounds.center;
            Vector2 size = boxCollider.bounds.size;

            Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);
            int objectCount = 0;
            foreach (Collider2D hit in hits)
            {
                if (hit.GetComponent<InputObject>() != null)
                {
                    objectCount++;
                }

                if(areaEnabled == false) continue;
                if (centerObject)
                {
                    if (hit.GetComponent<InputObject>() != null)
                    {
                        hit.transform.position = boxCollider.bounds.center;
                    }
                }
                if (freezeObject)
                {
                    if(hit.GetComponent<Rigidbody2D>() != null)
                    {
                        Destroy(hit.GetComponent<Rigidbody2D>());
                    }
                }
                if(parentContainer != null)
                {
                    if(hit.GetComponent<InputObject>() != null)
                    {
                        hit.transform.SetParent(parentContainer.transform);
                    }
                }
            }
            if(objectCount >= maxObjects)
            {
                areaEnabled = false;
            }
            else
            {
                areaEnabled = true;
            }
        }
    }
}
