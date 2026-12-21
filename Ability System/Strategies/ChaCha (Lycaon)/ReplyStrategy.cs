using System.Collections;
using GLTFast.Addons;
using UnityEngine;

public enum TypeAmeliorationReply
{
    Base,
    Amelioration1_Faiblesse,
    Amelioration2_TripleProjectile
}

[CreateAssetMenu(menuName = "Abilities/Strategies/Dash/ReplyDash", fileName = "ReplyStrategy")]
public class ReplyStrategy : TargetingStrategy
{
    [Header("Dash Settings")]
    public float dashDistance = 5f;
    public float dashDuration = 0.25f;
    public float hauteurSaut = 2f;

    [Header("Projectiles Settings")]
    public GameObject projectilePrefab;
    public float vitesseProjectile = 20f;
    public float degatsProjectile = 20f;
    [SerializeField] private float angleEventail = 15f;
    [SerializeField] private float dureeFaiblesse = 4f;

    [Header("Dmgs Settings")]
    public float rayonDegatsCorpsACorps = 2f;
    public float degatsCorpsACorps = 15f;
    public LayerMask EnemyMask;

    [Header("Upgrade")]
    public TypeAmeliorationReply typeAmelioration = TypeAmeliorationReply.Base;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();

        if (player != null && player.UseEnergy(energyCost))
        {
            InfligerDegatsProches(player.transform.position);
            TirerProjectiles(player);
            player.StartCoroutine(ExecuterDashArriereSaut(player));
        }
    }

    private IEnumerator ExecuterDashArriereSaut(PlayerController player)
    {
        Vector3 directionRecul = -player.transform.forward;
        Vector3 positionDepart = player.transform.position;
        float tempsEcoule = 0f;

        while (tempsEcoule < dashDuration)
        {
            tempsEcoule += Time.deltaTime;
            float progression = tempsEcoule / dashDuration;

            Vector3 deplacementHorizontal = directionRecul * (dashDistance / dashDuration) * Time.deltaTime;
            float hauteurActuelle = 4f * hauteurSaut * progression * (1f - progression);
            Vector3 positionVoulue = player.transform.position + deplacementHorizontal;
            positionVoulue.y = positionDepart.y + hauteurActuelle;

            Vector3 vecteurDeplacement = positionVoulue - player.transform.position;

            if (player.controller != null)
            {
                player.controller.Move(vecteurDeplacement);
            }

            yield return null;
        }
    }

    private void TirerProjectiles(PlayerController player)
    {
        if (projectilePrefab == null) return;

        Vector3 directionBase = player.transform.forward;
        Vector3 spawnPos = player.transform.position + directionBase * 1.2f + Vector3.up * 1f;

        if (typeAmelioration == TypeAmeliorationReply.Amelioration2_TripleProjectile)
        {
            InstancierEtConfigurerProjectile(spawnPos, directionBase);
            InstancierEtConfigurerProjectile(spawnPos, Quaternion.Euler(0, -angleEventail, 0) * directionBase);
            InstancierEtConfigurerProjectile(spawnPos, Quaternion.Euler(0, angleEventail, 0) * directionBase);
        }
        else
        {
            InstancierEtConfigurerProjectile(spawnPos, directionBase);
        }
    }

    private void InstancierEtConfigurerProjectile(Vector3 position, Vector3 direction)
    {
        GameObject projGo = Instantiate(projectilePrefab, position, Quaternion.LookRotation(direction));

        ProjectileAutoAvance avance = projGo.GetComponent<ProjectileAutoAvance>();
        if (avance == null)
        {
            avance = projGo.AddComponent<ProjectileAutoAvance>();
        }
        avance.vitesse = vitesseProjectile;

        if (typeAmelioration != TypeAmeliorationReply.Base)
        {
            OnProjectileHit impact = projGo.GetComponent<OnProjectileHit>();
            if (impact == null)
            {
                impact = projGo.AddComponent<OnProjectileHit>();
            }
            impact.dureeFaiblesse = dureeFaiblesse;
        }
    }

    private void InfligerDegatsProches(Vector3 centre)
    {
        Collider[] ennemisProches = Physics.OverlapSphere(centre, rayonDegatsCorpsACorps, EnemyMask);

        foreach (Collider col in ennemisProches)
        {
            if (col == null) continue;

            Enemy scriptEnnemi = col.GetComponent<Enemy>();
            if (scriptEnnemi == null) scriptEnnemi = col.GetComponentInParent<Enemy>();

            if (scriptEnnemi != null)
            {
                scriptEnnemi.TakeDamage((int)degatsCorpsACorps);
            }
        }
    }

    public float GetdureeFaiblesse()
    {
        return dureeFaiblesse;
    }
}

public class OnProjectileHit : MonoBehaviour
{
    public float dureeFaiblesse;

    private void OnTriggerEnter(Collider other)
    {
        EnemyStatus status = other.GetComponent<EnemyStatus>();
        if (status == null) status = other.GetComponentInParent<EnemyStatus>();

        if (status != null)
        {
            status.AppliquerFaiblesse(dureeFaiblesse);
        }
    }
}