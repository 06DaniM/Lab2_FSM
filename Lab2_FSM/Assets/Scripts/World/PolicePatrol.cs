using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PolicePatrol : MonoBehaviour
{
    [Header("Normal patrol")]
    public Transform guardPost;
    public Transform awayPoint;
    public float guardTime = 10f;
    public float awayTime = 8f;
    public float speed = 3f;

    [Header("Treasure stolen")]
    public GameObject treasure;
    public Transform[] alertPoints;
    public float alertSpeed = 5f;
    public float alertWaitTime = 1f;

    NavMeshAgent agent;
    int lastAlertIndex = -1;

    bool TreasureStolen => treasure != null && !treasure.activeInHierarchy;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        agent.speed = TreasureStolen ? alertSpeed : speed;
    }

    IEnumerator Start()
    {
        while (true)
        {
            if (!TreasureStolen)
            {
                yield return MoveTo(guardPost);
                yield return Wait(guardTime);
                if (TreasureStolen) continue;

                yield return MoveTo(awayPoint);
                yield return Wait(awayTime);
            }
            else
            {
                yield return MoveTo(NextAlertPoint());
                yield return Wait(alertWaitTime);
            }
        }
    }

    Transform NextAlertPoint()
    {
        if (alertPoints == null || alertPoints.Length == 0)
            return Random.value < 0.5f ? guardPost : awayPoint;

        int i = Random.Range(0, alertPoints.Length);
        if (alertPoints.Length > 1 && i == lastAlertIndex)
            i = (i + 1) % alertPoints.Length;
        lastAlertIndex = i;
        return alertPoints[i];
    }

    IEnumerator Wait(float seconds)
    {
        for (float t = 0f; t < seconds && !TreasureStolen; t += Time.deltaTime)
            yield return null;
    }

    IEnumerator MoveTo(Transform t)
    {
        agent.SetDestination(t.position);
        yield return null;
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance + 0.1f)
            yield return null;
    }
}