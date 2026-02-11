using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : Entity
{
    [Header("Player Settings")]
    public float moveSpeed = 4f;
    public float interactRadius = 1.5f;

    private Vector2 moveInput;
    public InputActionReference inputActionMove;
    public InputActionReference inputActionInteract;
    AudioSource audio_source;
    void Start()
    {
        audio_source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (IsSceneLoaded("DialogueScreen"))
        {
            moveInput = Vector2.zero;
            return;
        }
        moveInput = inputActionMove.action.ReadValue<Vector2>();
        HandleInteractionInput();

        if(audio_source != null && (moveInput.x != 0 || moveInput.y != 0))
        {
            audio_source.mute = false;
        }
        else
        {
            audio_source.mute = true;
        }
    }
    
    public bool IsSceneLoaded(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name == sceneName && scene.isLoaded)
                return true;
        }
        return false;
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    private void HandleInteractionInput()
    {
        if (inputActionInteract.action.WasReleasedThisFrame())
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRadius);
            foreach (Collider2D hit in hits)
            {
                NPC npc = hit.GetComponent<NPC>();
                if (npc != null)
                {
                    npc.Interact();
                    return;
                }
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Entity>() != null)
        {
            if (collision.GetComponent<Entity>().canInteracted)
            {
                GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/Interactable Icon");
                GameObject target = collision.gameObject;
                Instantiate(prefab, target.transform.position + new Vector3(0, 0.2f, -1), Quaternion.identity, target.transform);
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.GetComponent<Entity>() != null)
        {
            if (collision.GetComponent<Entity>().canInteracted)
            {
                foreach(Transform child in collision.transform)
                {
                    if(child.CompareTag("HoverIcon"))
                    {
                        Destroy(child.gameObject);
                    }
                }
            }
        }
    }
}
