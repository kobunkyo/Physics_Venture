using UnityEngine;
using System.Collections;

public class CameraFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 0, -10);
    public float followSmooth = 5f;

    [Header("Zoom Settings")]
    public float zoomSmooth = 5f;
    public float defaultZoom = 5f;
    private float targetZoom;

    [Header("Shake Settings")]
    public float shakeMagnitude = 0.2f;
    public float shakeDuration = 0.3f;

    private Camera cam;
    private Vector3 shakeOffset;
    private Coroutine shakeRoutine;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
            cam = Camera.main;

        targetZoom = defaultZoom;
    }

    [System.Obsolete]
    private void Start()
    {
        if (target == null)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
                target = player.transform;
            else
                Debug.LogWarning("CameraFollow: Tidak menemukan Player di scene!");
        }

        cam.orthographicSize = defaultZoom;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + offset + shakeOffset;
        Vector3 smoothedPos = Vector3.Lerp(transform.position, desiredPosition, followSmooth * Time.deltaTime);
        transform.position = smoothedPos;

        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, zoomSmooth * Time.deltaTime);
    }

    public void SetZoom(float zoomLevel)
    {
        targetZoom = Mathf.Max(0.1f, zoomLevel);
    }

    public void ResetZoom()
    {
        targetZoom = defaultZoom;
    }

    public void SetOffset(Vector3 newOffset)
    {
        offset = newOffset;
    }

    public void Shake(float duration = -1f, float magnitude = -1f)
    {
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        if (duration <= 0) duration = shakeDuration;
        if (magnitude <= 0) magnitude = shakeMagnitude;

        shakeRoutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            shakeOffset = (Vector3)Random.insideUnitCircle * magnitude;
            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
        shakeRoutine = null;
    }
}
