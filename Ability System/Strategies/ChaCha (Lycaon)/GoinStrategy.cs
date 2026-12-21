using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Dash/Goin", fileName = "GoinStrategy")]
public class GoinStrategy : TargetingStrategy
{
    [Header("Goin Settings")]
    public float dashDistance = 5f;
    private float CloserEnemy;
    public LayerMask EnemyMask;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();

        if (player != null && player.UseEnergy(energyCost))
        {
            Vector3 dashDirection = player.transform.forward;
            player.controller.Move(dashDirection * 5f);
            CloserEnemy = Vector3.Distance(player.transform.position, GameObject.FindGameObjectWithTag("Enemy").transform.position);
            if (CloserEnemy < 1)
            {
                player.transform.position = GameObject.FindGameObjectWithTag("Enemy").transform.position + (player.transform.position - GameObject.FindGameObjectWithTag("Enemy").transform.position).normalized * 1f;
                GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>().TakeDamage(10);
            }
        }
    }
}