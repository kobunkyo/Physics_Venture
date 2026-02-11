using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    [Header("Entity Settings")]
    public string characterName;
    public bool isStatic = false;
    protected SpriteRenderer spriteRenderer;
    protected Animator animator;
    public DialogueManager manager;
    protected Rigidbody2D rb;
    protected Vector2 lastPosition;
    private Vector2 smoothedVelocity;
    public bool canInteracted = false;

    void LateUpdate()
    {
        if (!isStatic)
        {
            UpdateDirectionAnimation();
            lastPosition = rb.position;
        }
    }

    protected virtual void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (animator == null){
            animator = GetComponent<Animator>();
            
            if (isStatic)
                animator.SetInteger("Direction", 4);
        }

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

    }

    public virtual void Interact()
    {
        Debug.Log($"{characterName} interacted!");
    }

    private void UpdateDirectionAnimation()
    {
        Vector2 currentVelocity = (rb.position - lastPosition) / Time.fixedDeltaTime;
        lastPosition = rb.position;

        // smoothing biar gak fluktuatif
        smoothedVelocity = Vector2.Lerp(smoothedVelocity, currentVelocity, 0.2f);

        bool isMoving = smoothedVelocity.sqrMagnitude > 0.0001f;
        animator.SetBool("IsMoving", isMoving);

        if (!isMoving) return;

        float angle = Mathf.Atan2(smoothedVelocity.x, smoothedVelocity.y) * Mathf.Rad2Deg;
        int directionIndex = Mathf.Abs(Mathf.RoundToInt(angle / 45f));

        spriteRenderer.flipX = smoothedVelocity.x < 0;
        animator.SetInteger("Direction", directionIndex);
    }

}
