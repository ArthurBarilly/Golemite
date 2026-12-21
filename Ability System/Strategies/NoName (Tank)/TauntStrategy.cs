using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Effects/Taunt", fileName = "TauntStrategy")]
public class TauntStrategy : TargetingStrategy
{
    [Header("Tank Settings")]
    public float timeDuration = 10f;
    public float DamageReduction = 0.7f;
    public LayerMask EnemyMask;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();

        if (player != null && player.UseEnergy(energyCost))
        {
            if (player is TankPlayer tankPlayer)
            {
                Debug.Log($"[TauntStrategy] Aggro + Red de {DamageReduction} pendant {timeDuration}sec");
                tankPlayer.ActivateTauntMode(timeDuration, DamageReduction);
            }
        }
    }
}