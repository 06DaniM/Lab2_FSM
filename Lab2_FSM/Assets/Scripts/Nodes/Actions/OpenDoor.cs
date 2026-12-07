using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Open Door", story: "Open [DoorBlocker] with key [HasKey] or tool [HasTool] and set [DoorOpen]", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d56")]
public partial class OpenDoor : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> DoorBlocker;
    [SerializeReference] public BlackboardVariable<bool> HasKey;
    [SerializeReference] public BlackboardVariable<bool> HasTool;
    [SerializeReference] public BlackboardVariable<bool> DoorOpen;

    protected override Status OnStart()
    {
        if (DoorOpen.Value) return Status.Success;
        if (DoorBlocker.Value == null || (!HasKey.Value && !HasTool.Value)) return Status.Failure;

        DoorBlocker.Value.SetActive(false);
        DoorOpen.Value = true;
        return Status.Success;
    }
}