using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(name: "Object Is Active", story: "[Target] is active", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d58")]
public partial class ObjectIsActive : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    public override bool IsTrue() => Target.Value != null && Target.Value.activeInHierarchy;
}