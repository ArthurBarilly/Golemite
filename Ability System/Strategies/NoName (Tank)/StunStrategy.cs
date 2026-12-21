using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Effects/Stun", fileName = "StunStrategy")]
public class StunStrategy : TargetingStrategy
{
    [Header("Stun Settings")]
    public float StunDuration = 2f;
    public float distanceDetectionEnnemi = 3f;
    public LayerMask EnemyMask;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();

        if (player != null && player.UseEnergy(energyCost))
        {
            if (player is Buck buckPlayer)
            {
                Collider[] ennemisProches = Physics.OverlapSphere(player.transform.position, distanceDetectionEnnemi, EnemyMask);
                Transform cibleLaPlusProche = ObtenirEnnemiLePlusProche(player.transform.position, ennemisProches);

                if (cibleLaPlusProche != null)
                {
                    EnemyStatus statusEnnemi = cibleLaPlusProche.GetComponent<EnemyStatus>();
                    if (statusEnnemi != null)
                    {
                        statusEnnemi.AppliquerCC(StunDuration);
                    }
                }
                else
                {
                    Debug.Log("Pas d'eenemis à stun");
                }
            }
        }
    }

    private Transform ObtenirEnnemiLePlusProche(Vector3 positionJoueur, Collider[] ennemis)
    {
        Transform plusProche = null;
        float distanceMin = Mathf.Infinity;
        foreach (Collider col in ennemis)
        {
            if (col == null) continue;
            float dist = Vector3.Distance(positionJoueur, col.transform.position);
            if (dist < distanceMin)
            {
                distanceMin = dist;
                plusProche = col.transform;
            }
        }
        return plusProche;
    }
}