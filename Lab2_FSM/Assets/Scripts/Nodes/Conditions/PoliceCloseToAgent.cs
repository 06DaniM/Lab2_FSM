using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[Condition(name: "Police Close To Agent", story: "[Police] is closer than [DetectionDistance] to [Agent]", category: "Thief", id: "5a1c0e7d2b3f4a6c8d9e0f1a2b3c4d5b")]
public partial class PoliceCloseToAgent : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> DetectionDistance;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    public override bool IsTrue()
    {
        if (Police.Value == null || Agent.Value == null) return false;
        return ThiefUtils.FlatDistance(Police.Value.transform.position, Agent.Value.transform.position) < DetectionDistance.Value;
    }
}