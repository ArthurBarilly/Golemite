using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Rupert/Smoke", fileName = "SmokeStrategy")]
public class SmokeStrategy : TargetingStrategy
{
    [Header("Smoke Settings")]
    [SerializeField] private GameObject smokeZonePrefab;
    [SerializeField] private float duration = 2f;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        Rupert rupert = targetingManager.GetComponent<Rupert>();
        if (rupert == null) return;

        if (rupert.UseEnergy(energyCost))
        {
            if (smokeZonePrefab != null)
            {
                GameObject smoke = Instantiate(smokeZonePrefab, rupert.transform.position, Quaternion.identity);
                if (smoke.TryGetComponent<SmokeZone>(out var zone))
                {
                    zone.Setup(duration);
                }
            }
        }
    }
}