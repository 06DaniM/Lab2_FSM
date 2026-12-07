using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Go To Nearest Refuge", story: "[Agent] runs to the nearest of [Refuges] at [Speed]", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d57")]
public partial class GoToNearestRefuge : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Refuges;
    [SerializeReference] public BlackboardVariable<float> Speed;

    NavMeshAgent nav;

    protected override Status OnStart()
    {
        nav = Agent.Value.GetComponent<NavMeshAgent>();
        GameObject best = null;
        float bestLen = float.MaxValue;

        foreach (var r in Refuges.Value)
        {
            if (r == null) continue;
            float len = PathLength(nav.transform.position, r.transform.position);
            if (len < bestLen) { bestLen = len; best = r; }
        }
        if (best == null) return Status.Failure;

        nav.speed = Speed.Value;
        nav.isStopped = false;
        nav.SetDestination(best.transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!nav.pathPending && nav.remainingDistance <= nav.stoppingDistance + 0.1f)
            return Status.Success;
        return Status.Running;
    }

    static float PathLength(Vector3 from, Vector3 to)
    {
        var path = new NavMeshPath();
        if (!NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete)
            return Vector3.Distance(from, to) + 1000f;

        float len = 0f;
        for (int i = 1; i < path.corners.Length; i++)
            len += Vector3.Distance(path.corners[i - 1], path.corners[i]);
        return len;
    }
}