using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Tank", fileName = "TankStrategy")]
public class TankStrategy : TargetingStrategy
{
    [Header("Tank Settings")]
    public float timeDuration = 5f;
    public LayerMask EnemyMask;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();

        if (player != null && player.UseEnergy(energyCost))
        {
            if (player is TankPlayer tankPlayer)
            {
                tankPlayer.hasDivineShield = true;
                tankPlayer.StartCoroutine(DivineShieldDurationRoutine(tankPlayer));
            }
        }
    }

    private IEnumerator DivineShieldDurationRoutine(TankPlayer tankPlayer)
    {
        yield return new WaitForSeconds(timeDuration);

        if (tankPlayer != null && tankPlayer.hasDivineShield)
        {
            tankPlayer.hasDivineShield = false;
            Debug.Log("[TankStrategy] plus d'invinsibilité");
        }
    }
}