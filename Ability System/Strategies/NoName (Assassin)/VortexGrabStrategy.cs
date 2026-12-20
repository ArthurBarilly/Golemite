using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "Abilities/Strategies/VortexGrab", fileName = "VortexGrabStrategy")]
public class VortexGrabStrategy : TargetingStrategy
{
    public enum GrabUpgradeMode
    {
        BaseSingleGrab,
        SingleGrabStun,
        VortexAOE
    }

    [Header("Upgrade Mode")]
    [SerializeField] private GrabUpgradeMode upgradeMode = GrabUpgradeMode.BaseSingleGrab;

    [Header("Base Settings")]
    [SerializeField] private float maxGrabDistance = 20f;
    [SerializeField] private float pullSpeed = 25f;
    [SerializeField] private float grabDamage = 10f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Upgrade 1 (Stun)")]
    [SerializeField] private float stunDuration = 1.5f;

    [Header("Upgrade 2 (Vortex Zone)")]
    [SerializeField] private float vortexRadius = 6f;
    [SerializeField] private float vortexForwardOffset = 10f;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();
        if (player == null || !player.UseEnergy(energyCost)) return;

        Camera playerCam = targetingManager.cam != null ? targetingManager.cam : Camera.main;
        if (playerCam == null) return;

        if (upgradeMode == GrabUpgradeMode.VortexAOE)
        {
            Vector3 vortexCenter = player.transform.position + (player.transform.forward * vortexForwardOffset);
            targetingManager.StartCoroutine(ExecuteVortexGrab(player, vortexCenter));
        }
        else
        {
            Ray cameraRay = playerCam.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(cameraRay, out RaycastHit hit, maxGrabDistance, enemyLayer))
            {
                Enemy targetEnemy = hit.collider.GetComponentInParent<Enemy>();
                if (targetEnemy != null)
                {
                    Vector3 pullDestination = player.transform.position + player.transform.forward * 1.5f;
                    targetingManager.StartCoroutine(PullEnemyRoutine(targetEnemy, pullDestination, true));
                }
            }
        }
    }

    private IEnumerator ExecuteVortexGrab(PlayerController player, Vector3 centerPoint)
    {
        Collider[] hits = Physics.OverlapSphere(centerPoint, vortexRadius, enemyLayer);
        HashSet<Enemy> uniqueEnemies = new HashSet<Enemy>();

        foreach (var col in hits)
        {
            Enemy e = col.GetComponentInParent<Enemy>();
            if (e != null && !uniqueEnemies.Contains(e))
            {
                uniqueEnemies.Add(e);
            }
        }

        List<Coroutine> activePulls = new List<Coroutine>();
        foreach (Enemy enemy in uniqueEnemies)
        {
            player.StartCoroutine(PullEnemyRoutine(enemy, centerPoint, false));
        }

        yield return null;
    }

    private IEnumerator PullEnemyRoutine(Enemy enemy, Vector3 destination, bool isPlayerDestination)
    {
        if (enemy == null) yield break;

        if (grabDamage > 0f)
        {
            enemy.TakeDamage(grabDamage, false, EnemyHealthCanvas.TypeDegat.Normal);
        }

        CharacterController cc = enemy.GetComponent<CharacterController>();
        Rigidbody rb = enemy.GetComponent<Rigidbody>();

        float stopDistance = isPlayerDestination ? 1.5f : 0.5f;

        while (enemy != null && Vector3.Distance(enemy.transform.position, destination) > stopDistance)
        {
            Vector3 dir = (destination - enemy.transform.position).normalized;
            Vector3 step = dir * pullSpeed * Time.deltaTime;

            if (cc != null && cc.enabled)
            {
                cc.Move(step);
            }
            else if (rb != null && !rb.isKinematic)
            {
                rb.MovePosition(rb.position + step);
            }
            else
            {
                enemy.transform.position += step;
            }

            yield return null;
        }

        if (enemy != null && (upgradeMode == GrabUpgradeMode.SingleGrabStun || upgradeMode == GrabUpgradeMode.VortexAOE))
        {
            if (enemy.TryGetComponent<EnemyStatus>(out var status))
            {
                status.AppliquerCC(stunDuration);
            }
        }
    }
}