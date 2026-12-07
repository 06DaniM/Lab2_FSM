using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(name: "Police Is Near", story: "[Police] is closer than [ReturnDistance] to [Treasure]", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d59")]
public partial class PoliceIsNear : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> ReturnDistance;
    [SerializeReference] public BlackboardVariable<GameObject> Treasure;

    public override bool IsTrue()
        => ThiefUtils.PoliceIsNear(Police.Value, Treasure.Value, ReturnDistance.Value);
}