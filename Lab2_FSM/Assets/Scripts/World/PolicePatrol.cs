using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PolicePatrol : MonoBehaviour
{
    public Transform guardPost;
    public Transform awayPoint;
    public float guardTime = 10f;
    public float awayTime = 8f;
    public float speed = 3f;

    NavMeshAgent agent;

    IEnumerator Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
        while (true)
        {
            yield return MoveTo(guardPost);
            yield return new WaitForSeconds(guardTime);
            yield return MoveTo(awayPoint);
            yield return new WaitForSeconds(awayTime);
        }
    }

    IEnumerator MoveTo(Transform t)
    {
        agent.SetDestination(t.position);
        yield return null;
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance + 0.1f)
            yield return null;
    }
}