using UnityEngine;

public class NPC : Entity
{
    [Header("NPC Settings")]
    public float wanderRadius = 2f;
    public float wanderSpeed = 1f;
    public float wanderDelay = 3f;
    public string dialogueTarget = "";

    [Tooltip("Set Wander Target Positions (optional)")]
    public Vector2[] targetPosition;

    protected Vector2 startPos;
    protected Vector2 targetPos;
    private float wanderTimer;
    private int currentTargetIndex = 0;
    private bool isWaiting = false;

    private void Start()
    {
        startPos = transform.position;
        wanderTimer = wanderDelay;

        if (targetPosition != null && targetPosition.Length > 0)
        {
            targetPos = targetPosition[0];
        }
        else
        {
            targetPos = startPos;
        }

        rb.mass = 999;
    }

    private void Update()
    {
        if (!isStatic && manager?.currentDialogueID != gameObject.GetInstanceID())
            Wander();
    }

    private void Wander()
    {
        if (targetPosition != null && targetPosition.Length > 0)
        {
            if (isWaiting)
            {
                wanderTimer -= Time.deltaTime;

                if (wanderTimer <= 0f)
                {
                    isWaiting = false;
                    wanderTimer = wanderDelay;
                }
                return;
            }

            // Gunakan Vector3 agar z tetap
            Vector3 moveDir = Vector3.MoveTowards(
                transform.position,
                new Vector3(targetPos.x, targetPos.y, transform.position.z),
                wanderSpeed * Time.deltaTime
            );

            transform.position = moveDir;

            if (Vector2.Distance(transform.position, targetPos) < 0.05f)
            {
                isWaiting = true;
                currentTargetIndex++;

                if (currentTargetIndex >= targetPosition.Length)
                    currentTargetIndex = 0;

                targetPos = targetPosition[currentTargetIndex];
            }
            return;
        }

        // Random wander
        wanderTimer -= Time.deltaTime;

        // Hitung posisi target baru
        Vector2 moveTarget = targetPos;
        Vector2 moveDirRandom = Vector2.MoveTowards(
            rb.position,
            moveTarget,
            wanderSpeed * Time.fixedDeltaTime
        );

        // Kalau waktunya pindah target
        if (wanderTimer <= 0f)
        {
            Vector2 randomOffset = Random.insideUnitCircle * wanderRadius;
            targetPos = startPos + randomOffset;
            wanderTimer = wanderDelay + Random.Range(-1f, 1f);
        }

        // Gerakkan NPC via Rigidbody2D (biar collide)
        rb.MovePosition(moveDirRandom);
    }

    public override void Interact()
    {
        base.Interact();
        if (manager == null || dialogueTarget == "") return;
        TextAsset jsonFile = Resources.Load<TextAsset>(dialogueTarget);
        DialogueData data = JsonUtility.FromJson<DialogueData>(jsonFile.text);

        manager.StartDialogue(data);
        manager.currentDialogueID = gameObject.GetInstanceID();
    }

    private void OpenDialogOrEvent()
    {
        Debug.Log($"{characterName}: Halo, aku NPC!");
    }
}
