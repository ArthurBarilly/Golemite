using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "Abilities/Strategies/Spells/Meteore", fileName = "MeteoreStrategy")]
public class MeteoreStrategy : TargetingStrategy
{
    [Header("AOE Settings")]
    [SerializeField] private LayerMask groundLayerMask = 1;
    [SerializeField] public float CircleRadius = 5f;

    [Header("Purple Settings")]
    [SerializeField] private GameObject meteorDefaultPrefab;
    [SerializeField] private int PurpleMeteoreCount = 10;
    [SerializeField] private float PurpleDamage = 30f;

    [Header("Red Settings")]
    [SerializeField] private GameObject meteorRedPrefab;
    [SerializeField] private int RedMeteoreCount = 14;
    [SerializeField] private float RedDamage = 20f;

    [Header("Blue Settings")]
    [SerializeField] private GameObject meteorBluePrefab;
    [SerializeField] private int BlueMeteoreCount = 6;
    [SerializeField] private float BlueDamage = 40f;

    [Header("Gold Settings")]
    [SerializeField] private GameObject meteorGoldPrefab;
    [SerializeField] private int GoldMeteoreCount = 8;
    [SerializeField] private float GoldDamage = 25f;


    [Header("Configuration des Pluies")]
    [SerializeField] private float rainDuration = 3f;
    [SerializeField] private float spawnHeight = 15f;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        Alpha caster = targetingManager.GetComponent<Alpha>();
        if (caster == null) return;

        Vector3 targetPoint = GetMouseWorldPosition(targetingManager);
        if (targetPoint == Vector3.zero) return;

        if (caster.UseEnergy(energyCost))
        {
            caster.StartCoroutine(SpawnMeteorRainRoutine(targetPoint, caster));
        }
    }

    private Vector3 GetMouseWorldPosition(TargetingManager targetingManager)
    {
        if (targetingManager.cam == null) return Vector3.zero;

        Ray ray = targetingManager.cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, 150f, groundLayerMask, QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }

        Alpha player = targetingManager.GetComponent<Alpha>();
        if (player != null)
        {
            return player.transform.position + player.transform.forward * 10f;
        }

        return Vector3.zero;
    }

    private IEnumerator SpawnMeteorRainRoutine(Vector3 centerPoint, Alpha caster)
    {
        GameObject activePrefab = meteorDefaultPrefab;
        int totalMeteorCount = PurpleMeteoreCount;
        float damageOrHeal = PurpleDamage;
        int elementIndex = caster.CurrentMissileType;

        switch (elementIndex)
        {
            case 0:
                activePrefab = meteorDefaultPrefab;
                totalMeteorCount = PurpleMeteoreCount;
                damageOrHeal = PurpleDamage;
                break;
            case 1:
                activePrefab = meteorRedPrefab;
                totalMeteorCount = RedMeteoreCount;
                damageOrHeal = RedDamage;
                break;
            case 2:
                activePrefab = meteorBluePrefab;
                totalMeteorCount = BlueMeteoreCount;
                damageOrHeal = BlueDamage;
                break;
            case 3:
                activePrefab = meteorGoldPrefab;
                totalMeteorCount = GoldMeteoreCount;
                damageOrHeal = GoldDamage;
                break;
        }

        float timeBetweenSpawns = rainDuration / totalMeteorCount;

        for (int i = 0; i < totalMeteorCount; i++)
        {
            Vector2 randomCirclePoint = Random.insideUnitCircle * CircleRadius;
            Vector3 targetPosition = centerPoint + new Vector3(randomCirclePoint.x, 0f, randomCirclePoint.y);
            Vector3 spawnPosition = targetPosition + Vector3.up * spawnHeight;

            if (activePrefab != null)
            {
                GameObject meteor = Instantiate(activePrefab, spawnPosition, Quaternion.LookRotation(Vector3.down));

                if (meteor.TryGetComponent<MeteorProjectile>(out var proj))
                {
                    proj.Setup(targetPosition, damageOrHeal, elementIndex);
                }
            }

            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }
}