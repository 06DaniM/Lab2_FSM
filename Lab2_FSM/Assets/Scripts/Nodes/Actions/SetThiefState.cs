using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Thief State", story: "Set [State] to [NewState]", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d52")]
public partial class SetThiefState : Action
{
    [SerializeReference] public BlackboardVariable<ThiefState> State;
    [SerializeReference] public BlackboardVariable<ThiefState> NewState;

    protected override Status OnStart()
    {
        State.Value = NewState.Value;
        return Status.Success;
    }
}