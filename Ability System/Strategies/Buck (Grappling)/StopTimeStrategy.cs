using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Buck/StopTime", fileName = "StopTimeStrategy")]
public class StopTimeStrategy : TargetingStrategy
{
    [Header("Circle Detection")]
    [SerializeField] private float circleRadius = 5f;
    [SerializeField] private float forwardOffset = 3f;

    [Header("Base Settings")]
    [SerializeField] private float ccDuration = 3f;
    [SerializeField] private GameObject freezeVfxPrefab;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Upgrade (Slow)")]
    [SerializeField] private bool applySlowAfterCC = false;
    [SerializeField] private float slowDuration = 2f;
    [SerializeField] private float slowAmount = 0.5f;

    [Header("Upgrade (Canalisation)")]
    [SerializeField] private bool lockPlayerOnCast = false;
    [SerializeField] private float playerLockDuration = 1.5f;
    [SerializeField] private string castAnimTrigger = "CastStopTime";

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();
        if (player == null || !player.UseEnergy(energyCost)) return;

        if (lockPlayerOnCast)
        {
            player.StartCoroutine(LockPlayerRoutine(player));
        }

        Vector3 circleCenter = player.transform.position + (player.transform.forward * forwardOffset);
        Collider[] hitColliders = Physics.OverlapSphere(circleCenter, circleRadius, enemyLayer);
        HashSet<Enemy> processedEnemies = new HashSet<Enemy>();

        foreach (var col in hitColliders)
        {
            if (col.gameObject == player.gameObject || col.transform.IsChildOf(player.transform)) continue;

            Enemy enemy = col.GetComponentInParent<Enemy>();
            if (enemy == null || processedEnemies.Contains(enemy)) continue;

            processedEnemies.Add(enemy);

            EnemyStatus status = enemy.GetComponent<EnemyStatus>() ?? enemy.GetComponentInChildren<EnemyStatus>();
            if (status != null)
            {
                status.AppliquerCC(ccDuration);

                if (applySlowAfterCC)
                {
                    enemy.StartCoroutine(ApplySlowAfterCCRoutine(status));
                }
            }

            if (freezeVfxPrefab != null)
            {
                GameObject vfx = Instantiate(freezeVfxPrefab, enemy.transform.position, Quaternion.identity);
                Destroy(vfx, ccDuration);
            }
        }
    }

    private IEnumerator LockPlayerRoutine(PlayerController player)
    {
        if (player.TryGetComponent<Animator>(out var anim) && !string.IsNullOrEmpty(castAnimTrigger))
        {
            anim.SetTrigger(castAnimTrigger);
        }

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        yield return new WaitForSeconds(playerLockDuration);
        if (cc != null) cc.enabled = true;
    }

    private IEnumerator ApplySlowAfterCCRoutine(EnemyStatus status)
    {
        yield return new WaitForSeconds(ccDuration);

        if (status != null)
        {
            status.AppliquerRalentissement(slowDuration, slowAmount);
        }
    }
}