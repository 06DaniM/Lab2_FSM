using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshObstacle))]
public class Door : MonoBehaviour
{
    public Transform hinge;
    public Transform interactionPoint;
    public float openAngle = 100f;
    public float openDuration = 1.5f;

    public bool IsOpen { get; private set; }
    public bool IsOpening { get; private set; }

    NavMeshObstacle obstacle;

    void Awake()
    {
        if (hinge == null) hinge = transform;
        obstacle = GetComponent<NavMeshObstacle>();
        obstacle.carving = true;
        obstacle.enabled = true;
    }

    public bool CanBeOpenedBy(ThiefInventory inv) => inv != null && inv.HasKey && inv.HasTool;

    public void BeginOpen()
    {
        if (IsOpen || IsOpening) return;
        StartCoroutine(OpenRoutine());
    }

    IEnumerator OpenRoutine()
    {
        IsOpening = true;
        Quaternion from = hinge.localRotation;
        Quaternion to = from * Quaternion.Euler(0f, openAngle, 0f);
        for (float t = 0f; t < openDuration; t += Time.deltaTime)
        {
            hinge.localRotation = Quaternion.Slerp(from, to, t / openDuration);
            yield return null;
        }
        hinge.localRotation = to;
        obstacle.enabled = false;
        IsOpening = false;
        IsOpen = true;
    }
}