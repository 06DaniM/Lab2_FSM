using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Thief Wander", story: "[Agent] wanders at [Speed] within [Radius] until [Police] is farther than [AwayDistance] from [Treasure]", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d54")]
public partial class ThiefWander : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> Radius;
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> AwayDistance;
    [SerializeReference] public BlackboardVariable<GameObject> Treasure;

    NavMeshAgent nav;

    protected override Status OnStart()
    {
        nav = Agent.Value.GetComponent<NavMeshAgent>();
        nav.speed = Speed.Value;
        nav.isStopped = false;

        Vector3 random = nav.transform.position + UnityEngine.Random.insideUnitSphere * Radius.Value;
        if (!NavMesh.SamplePosition(random, out NavMeshHit hit, Radius.Value, NavMesh.AllAreas))
            return Status.Failure;

        nav.SetDestination(hit.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (ThiefUtils.PoliceIsAway(Police.Value, Treasure.Value, AwayDistance.Value))
            return Status.Success;

        if (!nav.pathPending && nav.remainingDistance <= nav.stoppingDistance + 0.1f)
            return Status.Success;

        return Status.Running;
    }
}