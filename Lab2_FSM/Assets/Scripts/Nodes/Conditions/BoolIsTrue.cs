using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;


[Serializable, GeneratePropertyBag]
[Condition(name: "Bool Is True", story: "[Value] is true", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d5a")]
[MovedFrom(true, sourceClassName: "BoolIsTrueCondition")]
public partial class BoolIsTrueCondition : Condition
{
    [SerializeReference] public BlackboardVariable<bool> Value;

    public override bool IsTrue() => Value != null && Value.Value;
}