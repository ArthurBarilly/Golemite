using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Boost/rage", fileName = "RageStrategy")]
public class RageStrategy : TargetingStrategy
{
    [Header("Rage Settings")]
    public float UltDuration = 8f;
    public float degatsBrulure = 3f;
    public float timeDuration = 5f;
    public int maxCumulEffect = 5;
    public LayerMask EnemyMask;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        Rupert rupert = targetingManager.GetComponent<Rupert>();
        if (rupert == null) return;

        rupert.ultBurnDamage = degatsBrulure;
        rupert.ultBurnDuration = timeDuration;
        rupert.ultMaxStacks = maxCumulEffect;

        rupert.StartCoroutine(ApplyUltBuff(rupert));
    }

    private IEnumerator ApplyUltBuff(Rupert rupert)
    {
        rupert.isUltActive = true;
        Debug.Log("<color=red>[ULTIMATE]</color> Mode Rage (brulure on hit)");

        yield return new WaitForSeconds(UltDuration);

        rupert.isUltActive = false;
        Debug.Log("<color=white>[ULTIMATE]</color> fin d'ult");
    }
}