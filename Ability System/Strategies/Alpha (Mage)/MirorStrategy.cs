using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Dash/Miror", fileName = "MirorStrategy")]
public class MirorStrategy : TargetingStrategy
{
    [Header("Dash Settings")]
    public float dashDistance = 3f;
    [SerializeField] private float invincibilityDuration = 3f;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        Alpha player = targetingManager.GetComponent<Alpha>();
        if (player == null) return;

        PlayerStatus status = player.GetComponent<PlayerStatus>();

        if (player.UseEnergy(energyCost))
        {
            Vector3 dashDirection = player.transform.forward;
            if (player.controller != null)
            {
                player.controller.Move(dashDirection * dashDistance);
            }
            if (status != null)
            {
                player.StartCoroutine(InvincibilityRoutine(status));
            }
        }
    }

    private IEnumerator InvincibilityRoutine(PlayerStatus status)
    {
        status.isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        status.isInvincible = false;
    }
}