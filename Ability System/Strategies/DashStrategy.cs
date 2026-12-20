using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Dash/SimpleDash", fileName = "SimpleDashStrategy")]
public class DashStrategy : TargetingStrategy
{
    [Header("Dash Settings")]
    public float dashDistance = 5f;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();

        if (player != null && player.UseEnergy(energyCost))
        {
            Vector3 dashDirection = player.transform.forward;
            player.controller.Move(dashDirection * 5f);
        }
    }
}