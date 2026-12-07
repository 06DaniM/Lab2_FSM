using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Stop Agent", story: "[Agent] stops", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d53")]
public partial class StopAgentAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnStart()
    {
        var nav = Agent.Value.GetComponent<NavMeshAgent>();
        nav.ResetPath();
        nav.isStopped = true;
        return Status.Success;
    }
}