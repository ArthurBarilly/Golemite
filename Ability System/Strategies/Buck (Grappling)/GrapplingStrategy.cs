using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "Abilities/Strategies/Grappling", fileName = "GrapplingStrategy")]
public class GrapplingStrategy : TargetingStrategy
{
    [Header("Grappling Settings")]
    public float maxGrappleDistance = 25f;
    public float grappleDelayTime = 0.05f;
    public float vitessePropulsion = 20f;
    public LayerMask grappleLayerMask = ~0;

    [Header("Upgrade (Enemy Grab)")]
    public bool isEnemyGrabUnlocked = false;
    public float grabEnemyDamage = 10f;
    public float grabSpeed = 25f;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>() ?? targetingManager.GetComponentInParent<PlayerController>();
        if (player == null || !player.UseEnergy(energyCost)) return;

        targetingManager.StartCoroutine(ExecuteGrappleRoutine(player, targetingManager));
    }

    private IEnumerator ExecuteGrappleRoutine(PlayerController player, TargetingManager targetingManager)
    {
        Camera playerCam = targetingManager.cam != null ? targetingManager.cam : Camera.main;
        if (playerCam == null) yield break;

        Vector3 rayOrigin = player.transform.position + Vector3.up * 1.2f;
        Ray cameraRay = playerCam.ScreenPointToRay(Mouse.current.position.ReadValue());

        Vector3 targetPoint = rayOrigin + playerCam.transform.forward * maxGrappleDistance;
        RaycastHit camHit;

        bool hasHit = Physics.Raycast(cameraRay, out camHit, maxGrappleDistance, grappleLayerMask, QueryTriggerInteraction.Ignore);

        if (hasHit && camHit.collider.gameObject != player.gameObject && !camHit.collider.transform.IsChildOf(player.transform))
        {
            targetPoint = camHit.point;

            if (isEnemyGrabUnlocked && camHit.collider.CompareTag("Enemy") && camHit.collider.TryGetComponent<Enemy>(out var enemy))
            {
                yield return PullEnemyToPlayer(player, enemy, camHit.point);
                yield break;//arret apres grab
            }
        }

        Vector3 direction = (targetPoint - rayOrigin).normalized;
        Vector3 grapplePoint = targetPoint;

        Collider[] playerColliders = player.GetComponentsInChildren<Collider>();
        foreach (var col in playerColliders) col.enabled = false;

        if (Physics.Raycast(rayOrigin, direction, out RaycastHit hit, maxGrappleDistance, grappleLayerMask, QueryTriggerInteraction.Ignore))
        {
            grapplePoint = hit.point;
        }

        foreach (var col in playerColliders) col.enabled = true;

        bool isFloor = hasHit && camHit.normal.y > 0.4f;
        Vector3 moveDir;

        if (isFloor)
        {
            Vector3 rawDirection = (grapplePoint - player.transform.position);
            moveDir = Vector3.ProjectOnPlane(rawDirection, camHit.normal).normalized;
            if (moveDir.sqrMagnitude < 0.001f) moveDir = player.transform.forward;
        }
        else
        {
            moveDir = (grapplePoint - player.transform.position).normalized;
            if (grapplePoint.y < player.transform.position.y && moveDir.y < 0)
            {
                moveDir.y = 0;
                moveDir.Normalize();
            }
        }

        player.ModifierVisuelCorde(true, grapplePoint);
        yield return new WaitForSeconds(grappleDelayTime);

        player.DefinirVolGrappin(true);

        CharacterController cc = player.GetComponent<CharacterController>();
        Rigidbody rb = player.GetComponent<Rigidbody>();

        float distanceTotal = Vector3.Distance(player.transform.position, grapplePoint);
        float timerVol = 0f;
        float maxVolTime = (distanceTotal / vitessePropulsion) + 0.3f;

        while (timerVol < maxVolTime)
        {
            timerVol += Time.deltaTime;
            player.ModifierVisuelCorde(true, grapplePoint);

            Vector3 step = moveDir * vitessePropulsion * Time.deltaTime;

            if (isFloor)
            {
                step.y = Mathf.Max(step.y, 0f);
            }

            if (cc != null && cc.enabled)
            {
                cc.Move(step);
            }
            else if (rb != null)
            {
                rb.MovePosition(rb.position + step);
            }
            else
            {
                player.transform.position += step;
            }

            if (Vector3.Distance(player.transform.position, grapplePoint) < 2.0f)
            {
                break;
            }

            yield return null;
        }

        player.ModifierVisuelCorde(false);
        player.DefinirVolGrappin(false);

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }
    }

    private IEnumerator PullEnemyToPlayer(PlayerController player, Enemy enemy, Vector3 hitPoint)
    {
        player.ModifierVisuelCorde(true, enemy.transform.position);
        enemy.TakeDamage(grabEnemyDamage);
        Vector3 targetPosition = player.transform.position + player.transform.forward * 1.5f;
        float distance = Vector3.Distance(enemy.transform.position, targetPosition);

        CharacterController enemyCC = enemy.GetComponent<CharacterController>();
        Rigidbody enemyRB = enemy.GetComponent<Rigidbody>();

        while (Vector3.Distance(enemy.transform.position, targetPosition) > 1.5f)
        {
            targetPosition = player.transform.position + player.transform.forward * 1.5f;
            Vector3 pullDir = (targetPosition - enemy.transform.position).normalized;
            Vector3 step = pullDir * grabSpeed * Time.deltaTime;

            player.ModifierVisuelCorde(true, enemy.transform.position + Vector3.up * 1f);

            if (enemyCC != null && enemyCC.enabled)
            {
                enemyCC.Move(step);
            }
            else if (enemyRB != null && !enemyRB.isKinematic)
            {
                enemyRB.MovePosition(enemyRB.position + step);
            }
            else
            {
                enemy.transform.position += step;
            }

            yield return null;
        }

        player.ModifierVisuelCorde(false);
    }
}