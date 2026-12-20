using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAbilityBranch", menuName = "Abilities/Ability Branch")]
public class AbilityBranchData : ScriptableObject
{
    [Header("Base")]
    public Ability defaultAbility;

    [Header("Evolutions")]
    public Ability[] upgradeOptions;
}