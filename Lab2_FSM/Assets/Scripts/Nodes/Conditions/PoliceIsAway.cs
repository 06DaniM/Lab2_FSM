using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(name: "Police Is Away", story: "[Police] is farther than [AwayDistance] from [Treasure]", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d51")]
public partial class PoliceIsAwayCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> AwayDistance;
    [SerializeReference] public BlackboardVariable<GameObject> Treasure;

    public override bool IsTrue()
        => ThiefUtils.PoliceIsAway(Police.Value, Treasure.Value, AwayDistance.Value);
}