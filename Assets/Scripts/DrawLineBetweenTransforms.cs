using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class DrawLineBetweenTransforms : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    private LineRenderer line;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
    }

    void Update()
    {
        if (pointA == null || pointB == null) return;

        line.SetPosition(0, pointA.position);
        line.SetPosition(1, pointB.position);
    }
}
