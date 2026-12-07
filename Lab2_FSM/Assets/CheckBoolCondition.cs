using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckBool", story: "[X] = [True]", category: "Conditions", id: "041f40f804ccfa9515373ec90b6a0df6")]
public partial class CheckBoolCondition : Condition
{
    [SerializeReference] public BlackboardVariable<bool> X;
    [SerializeReference] public BlackboardVariable<bool> True;

    public override bool IsTrue()
    {
        return true;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
