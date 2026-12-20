using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Buck/CoinFlip", fileName = "CoinFlipStrategy")]
public class CoinFlipStrategy : TargetingStrategy
{
    public enum CoinFlipUpgradeMode
    {
        DefaultRandom,
        AlwaysHeads,
        AlwaysTails
    }

    [Header("Upgrade Mode")]
    [SerializeField] private CoinFlipUpgradeMode upgradeMode = CoinFlipUpgradeMode.DefaultRandom;

    [Header("Animation")]
    [SerializeField] private string animTriggerName = "CoinFlip";
    [SerializeField] private float animDuration = 0.4f;

    [Header("Pile (Backstab)")]
    [SerializeField] private float backstabDetectionRadius = 12f;
    [SerializeField] private float heavyDamage = 50f;
    [SerializeField] private float microCCDuration = 0.4f;

    [Header("Face (Bump)")]
    [SerializeField] private float pushDetectionRadius = 8f;
    [SerializeField] private float pushDistance = 6f;
    [SerializeField] private float pushSpeed = 25f;
    [Header("Amélio Face")]
    [SerializeField] private float pushDamage = 30f;
    [SerializeField] private float pushCCDuration = 1.0f;

    [Header("Autre")]
    [SerializeField] private LayerMask enemyLayer;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();
        if (player == null || !player.UseEnergy(energyCost)) return;

        if (player.TryGetComponent<Animator>(out var anim))
        {
            anim.SetTrigger(animTriggerName);
        }
        player.StartCoroutine(ExecuteCoinFlipRoutine(player));
    }

    private IEnumerator ExecuteCoinFlipRoutine(PlayerController player)
    {
        yield return new WaitForSeconds(animDuration);

        bool isHeads = false;

        switch (upgradeMode)
        {
            case CoinFlipUpgradeMode.AlwaysHeads:
                isHeads = true;
                break;
            case CoinFlipUpgradeMode.AlwaysTails:
                isHeads = false;
                break;
            case CoinFlipUpgradeMode.DefaultRandom:
            default:
                isHeads = Random.value > 0.5f;
                break;
        }

        if (isHeads)
        {
            ExecuteBackstab(player);
        }
        else
        {
            ExecutePushBack(player);
        }
    }

    private void ExecuteBackstab(PlayerController player)
    {
        Enemy target = FindClosestEnemy(player.transform.position, backstabDetectionRadius);
        if (target == null) return;

        Vector3 positionBehind = target.transform.position - (target.transform.forward * 1.2f);

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.position = positionBehind;
        player.transform.rotation = Quaternion.LookRotation(target.transform.position - player.transform.position);
        if (cc != null) cc.enabled = true;

        target.TakeDamage(heavyDamage, false, EnemyHealthCanvas.TypeDegat.Normal);

        if (target.TryGetComponent<EnemyStatus>(out var status))
        {
            status.AppliquerCC(microCCDuration);
        }
    }

    private void ExecutePushBack(PlayerController player)
    {
        Enemy target = FindClosestEnemy(player.transform.position, pushDetectionRadius);
        if (target == null) return;

        Vector3 pushDirection = (target.transform.position - player.transform.position).normalized;
        pushDirection.y = 0;

        player.StartCoroutine(ForceMoveEnemy(target, pushDirection, pushDistance, pushSpeed));
    }

    private IEnumerator ForceMoveEnemy(Enemy enemy, Vector3 direction, float distance, float speed)
    {
        float moved = 0f;
        CharacterController cc = enemy.GetComponent<CharacterController>();
        Rigidbody rb = enemy.GetComponent<Rigidbody>();

        while (moved < distance && enemy != null)
        {
            float step = speed * Time.deltaTime;
            if (cc != null && cc.enabled)
            {
                cc.Move(direction * step);
            }
            else if (rb != null && !rb.isKinematic)
            {
                rb.MovePosition(rb.position + direction * step);
            }
            else
            {
                enemy.transform.position += direction * step;
            }

            moved += step;
            yield return null;
        }

        if (enemy != null)
        {
            if (pushDamage > 0f)
            {
                enemy.TakeDamage(pushDamage, false, EnemyHealthCanvas.TypeDegat.Normal);
            }
            if (pushCCDuration > 0f && enemy.TryGetComponent<EnemyStatus>(out var status))
            {
                status.AppliquerCC(pushCCDuration);
            }
        }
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

    public void SetUpgradeMode(CoinFlipUpgradeMode newMode)
    {
        upgradeMode = newMode;
    }
}