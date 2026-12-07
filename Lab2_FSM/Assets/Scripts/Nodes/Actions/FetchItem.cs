using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Fetch Item", story: "[Agent] fetches [Item] at [Speed]; abort if [Police] is closer than [ReturnDistance] to [Treasure]", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d55")]
public partial class FetchItemAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Item;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> PickupDistance;
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> ReturnDistance;
    [SerializeReference] public BlackboardVariable<GameObject> Treasure;

    NavMeshAgent nav;
    ThiefInventory inventory;
    Collectible collectible;

    protected override Status OnStart()
    {
        if (Item.Value == null) return Status.Failure;
        collectible = Item.Value.GetComponent<Collectible>();
        if (collectible == null) return Status.Failure;
        if (collectible.IsCollected) return Status.Success;
        if (!collectible.CanBeCollected) return Status.Failure;

        nav = Agent.Value.GetComponent<NavMeshAgent>();
        inventory = Agent.Value.GetComponent<ThiefInventory>();
        nav.speed = Speed.Value;
        nav.isStopped = false;
        nav.SetDestination(Item.Value.transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (ThiefUtils.PoliceIsNear(Police.Value, Treasure.Value, ReturnDistance.Value))
        {
            nav.ResetPath();
            return Status.Failure;
        }

        float d = ThiefUtils.FlatDistance(Agent.Value.transform.position, Item.Value.transform.position);
        if (d <= PickupDistance.Value)
            return collectible.Collect(inventory) ? Status.Success : Status.Failure;

        return Status.Running;
    }
}