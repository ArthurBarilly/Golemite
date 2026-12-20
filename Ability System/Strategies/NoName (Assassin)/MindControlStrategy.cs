using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/MindControl", fileName = "MindControlStrategy")]
public class MindControlStrategy : TargetingStrategy
{
    public enum MindControlUpgrade
    {
        BaseSingleTarget,
        MassChaos,
        PuppetUntilDeath
    }

    [Header("Upgrade Mode")]
    [SerializeField] private MindControlUpgrade upgradeMode = MindControlUpgrade.BaseSingleTarget;

    [Header("Base Settings")]
    [SerializeField] private float detectionRadius = 10f;
    [SerializeField] private float controlDuration = 3f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Upgrade 1 (Chaos de Zone)")]
    [SerializeField] private float massChaosRadius = 8f;
    [SerializeField] private float massChaosForwardOffset = 4f;

    [Header("Upgrade 2 (Marionnette)")]
    [SerializeField] private float percentDamagePerSecond = 0.05f;
    [SerializeField] private string bossTag = "Boss";

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();
        if (player == null || !player.UseEnergy(energyCost)) return;

        if (upgradeMode == MindControlUpgrade.MassChaos)
        {
            Vector3 zoneCenter = player.transform.position + (player.transform.forward * massChaosForwardOffset);
            ExecuteMassChaos(player, zoneCenter);
        }
        else
        {
            Enemy target = FindClosestEnemy(player.transform.position, detectionRadius);
            if (target != null)
            {
                bool isBoss = target.CompareTag(bossTag);
                bool isPuppetMode = (upgradeMode == MindControlUpgrade.PuppetUntilDeath) && !isBoss;

                player.StartCoroutine(ControlEnemyRoutine(target, isPuppetMode ? -1f : controlDuration, isPuppetMode));
            }
        }

        ability.Execute(player.transform.position, targetingManager);
    }
    private IEnumerator ControlEnemyRoutine(Enemy controlledEnemy, float duration, bool isPuppetUntilDeath)
    {
        if (controlledEnemy == null) yield break;
        if (controlledEnemy.TryGetComponent<EnemyStatus>(out var status))
        {
            status.AppliquerCC(duration);
        }

        Coroutine dotCoroutine = null;
        if (isPuppetUntilDeath)
        {
            dotCoroutine = controlledEnemy.StartCoroutine(PuppetDamageOverTimeRoutine(controlledEnemy));
        }

        float timer = 0f;
        while (controlledEnemy != null)
        {
            if (!isPuppetUntilDeath && timer >= duration)
            {
                break;
            }

            Enemy victimTarget = FindClosestOtherEnemy(controlledEnemy);
            if (victimTarget != null)
            {
                MakeEnemyAttackOther(controlledEnemy, victimTarget);
            }

            yield return new WaitForSeconds(1.0f);
            timer += 1.0f;
        }

        if (controlledEnemy != null)
        {
            if (dotCoroutine != null) controlledEnemy.StopCoroutine(dotCoroutine);
        }
    }

    private void ExecuteMassChaos(PlayerController player, Vector3 zoneCenter)
    {
        Collider[] cols = Physics.OverlapSphere(zoneCenter, massChaosRadius, enemyLayer);
        List<Enemy> enemiesInZone = new List<Enemy>();

        foreach (var col in cols)
        {
            Enemy e = col.GetComponentInParent<Enemy>();
            if (e != null && !enemiesInZone.Contains(e))
            {
                enemiesInZone.Add(e);
            }
        }

        foreach (var enemy in enemiesInZone)
        {
            player.StartCoroutine(ControlEnemyRoutine(enemy, controlDuration, false));
        }
    }

    private IEnumerator PuppetDamageOverTimeRoutine(Enemy enemy)
    {
        while (enemy != null)
        {
            yield return new WaitForSeconds(1.0f);
            if (enemy != null)
            {
                float damage = enemy.maxHealth * percentDamagePerSecond;
                enemy.TakeDamage(damage, false, EnemyHealthCanvas.TypeDegat.Normal);
            }
        }
    }

    private void MakeEnemyAttackOther(Enemy attacker, Enemy victim)
    {
        attacker.transform.LookAt(victim.transform);
        victim.TakeDamage(attacker.damage, false, EnemyHealthCanvas.TypeDegat.Normal);
    }

    private Enemy FindClosestEnemy(Vector3 center, float radius)
    {
        Collider[] cols = Physics.OverlapSphere(center, radius, enemyLayer);
        Enemy closest = null;
        float minDistance = Mathf.Infinity;

        foreach (var col in cols)
        {
            Enemy e = col.GetComponentInParent<Enemy>();
            if (e != null)
            {
                float dist = Vector3.Distance(center, e.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closest = e;
                }
            }
        }
        return closest;
    }

    private Enemy FindClosestOtherEnemy(Enemy self)
    {
        Collider[] cols = Physics.OverlapSphere(self.transform.position, 15f, enemyLayer);
        Enemy closest = null;
        float minDistance = Mathf.Infinity;

        foreach (var col in cols)
        {
            Enemy e = col.GetComponentInParent<Enemy>();
            if (e != null && e != self)
            {
                float dist = Vector3.Distance(self.transform.position, e.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closest = e;
                }
            }
        }
        return closest;
    }
}