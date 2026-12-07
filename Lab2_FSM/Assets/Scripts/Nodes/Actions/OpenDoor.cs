using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Open Door", story: "[Agent] opens [Door] at [Speed]; abort if [Police] is closer than [ReturnDistance] to [Treasure]", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d56")]
public partial class OpenDoor : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> DoorObject;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> InteractDistance;
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> ReturnDistance;
    [SerializeReference] public BlackboardVariable<GameObject> Treasure;

    NavMeshAgent nav;
    ThiefInventory inventory;
    Door door;
    bool opening;

    protected override Status OnStart()
    {
        opening = false;
        door = DoorObject.Value != null ? DoorObject.Value.GetComponent<Door>() : null;
        if (door == null) return Status.Failure;
        if (door.IsOpen) return Status.Success;

        nav = Agent.Value.GetComponent<NavMeshAgent>();
        inventory = Agent.Value.GetComponent<ThiefInventory>();
        if (!door.CanBeOpenedBy(inventory)) return Status.Failure;

        if (door.IsOpening) { nav.ResetPath(); opening = true; return Status.Running; }

        nav.speed = Speed.Value;
        nav.isStopped = false;
        nav.SetDestination(door.interactionPoint.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (door.IsOpen) return Status.Success;

        if (ThiefUtils.PoliceIsNear(Police.Value, Treasure.Value, ReturnDistance.Value))
        {
            nav.ResetPath();
            return Status.Failure;
        }

        if (!opening)
        {
            float d = ThiefUtils.FlatDistance(Agent.Value.transform.position, door.interactionPoint.position);
            if (d <= InteractDistance.Value)
            {
                nav.ResetPath();
                door.BeginOpen();
                opening = true;
            }
        }
        return Status.Running;
    }
}