using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckBool", story: "[X] = [True]", category: "Conditions", id: "041f40f804ccfa9515373ec90b6a0df6")]
[MovedFrom(true, sourceClassName: "CheckBoolCondition")]
public partial class CheckBool : Condition
{
    [SerializeReference] public BlackboardVariable<bool> X;
    [SerializeReference] public BlackboardVariable<bool> True;

    public override bool IsTrue() { return true; }
}
