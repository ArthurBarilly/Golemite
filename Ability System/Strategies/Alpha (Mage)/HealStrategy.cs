using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Spells/Heal", fileName = "HealStrategy")]
public class HealStrategy : TargetingStrategy
{
    [Header("Heal Settings")]
    [SerializeField] public float HealDistance = 5f;
    [SerializeField] private float HealAmount = 30f;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController caster = targetingManager.GetComponent<PlayerController>();
        if (caster == null) return;

        if (caster.UseEnergy(energyCost))
        {
            GameObject[] allPlayers = GameObject.FindGameObjectsWithTag("Player");

            foreach (GameObject playerObj in allPlayers)
            {
                float distance = Vector3.Distance(caster.transform.position, playerObj.transform.position);
                if (distance <= HealDistance)
                {
                    PlayerController targetPlayer = playerObj.GetComponent<PlayerController>();

                    if (targetPlayer != null)
                    {
                        targetPlayer.Regen(HealAmount);
                        Debug.Log($"{playerObj.name} gagne {HealAmount} hp, il a {targetPlayer.CurrentHealth} hp");
                    }
                }
            }
        }
    }
}