using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/ThrowWeapon", fileName = "ThrowWeaponStrategy")]
public class ThrowWeaponStrategy : TargetingStrategy
{
    [Header("Throw Settings")]
    public GameObject weaponProjectilePrefab;
    public float distanceDetectionEnnemi = 15f;
    public float vitesseProjection = 25f;
    public float degatsEnnemi = 15f;
    public LayerMask EnemyMask;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        Rupert rupert = targetingManager.GetComponent<Rupert>();
        if (rupert == null) return;

        PlayerController player = targetingManager.GetComponent<PlayerController>();

        Collider[] ennemisProches = Physics.OverlapSphere(targetingManager.transform.position, distanceDetectionEnnemi, EnemyMask);
        Transform cible = ObtenirEnnemiLePlusProche(targetingManager.transform.position, ennemisProches);

        if (rupert.hasHand1)
        {
            if (player != null && !player.UseEnergy(energyCost)) return;

            rupert.LancerArmeGauche(cible, vitesseProjection, degatsEnnemi, weaponProjectilePrefab);

            if (ability is TwoPhaseAbility twoPhase)
            {
                twoPhase.cooldown = twoPhase.phase1Cooldown;
            }
        }
        else if (rupert.hasHand2)
        {
            if (player != null && !player.UseEnergy(energyCost)) return;

            rupert.LancerArmeDroite(cible, vitesseProjection, degatsEnnemi, weaponProjectilePrefab);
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
            if (dist < distanceMin) { distanceMin = dist; plusProche = col.transform; }
        }
        return plusProche;
    }
}