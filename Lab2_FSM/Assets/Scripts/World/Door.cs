using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform hinge;
    public GameObject doorBlocker;
    public float openAngle = 100f;
    public float openDuration = 1.5f;

    bool opened;

    void Awake()
    {
        if (hinge == null) hinge = transform;
    }

    void Update()
    {
        if (!opened && doorBlocker != null && !doorBlocker.activeSelf)
        {
            opened = true;
            StartCoroutine(OpenRoutine());
        }
    }

    IEnumerator OpenRoutine()
    {
        Quaternion from = hinge.localRotation;
        Quaternion to = from * Quaternion.Euler(0f, openAngle, 0f);
        for (float t = 0f; t < openDuration; t += Time.deltaTime)
        {
            hinge.localRotation = Quaternion.Slerp(from, to, t / openDuration);
            yield return null;
        }
        hinge.localRotation = to;
    }
}