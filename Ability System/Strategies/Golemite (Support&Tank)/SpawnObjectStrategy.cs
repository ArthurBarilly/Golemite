using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/SpawnObject", fileName = "SpawnObjectStrategy")]
public class SpawnObjectStrategy : TargetingStrategy
{
    public enum SpawnObjectUpgrade
    {
        None,
        ThornField,
        Earthquake,
        MountainEject
    }

    [Header("Base Settings")]
    public GameObject prefabToSpawn;
    public float distanceInFront = 3f;
    public float height = 5f;
    public float width = 1f;
    public float riseSpeed = 3f;
    public float duration = 10f;

    [Header("Upgrade")]
    public SpawnObjectUpgrade currentUpgrade = SpawnObjectUpgrade.None;

    [Header("Upgrade1 (ThornField)")]
    [SerializeField] private GameObject thornVfxPrefab;
    [SerializeField] private float thornRadius = 4f;
    [SerializeField] private float thornDmgPerSec = 3f;
    [SerializeField] private float thornDmgDuration = 3f;
    [SerializeField] private float thornSlowMultiplier = 0.8f;//met à 80%de la vitesse

    [Header("Upgrade2 (Earthquake)")]
    [SerializeField] private float earthquakeRadius = 15f;
    [SerializeField] private float earthquakeSlowDuration = 3f;
    [SerializeField] private float earthquakeSlowAmount = 0.5f;

    [Header("Upgrade3 (MountainEject)")]
    [SerializeField] private float ejectRadius = 4f;
    [SerializeField] private float ejectForce = 15f;

    [Header("Autre")]
    [SerializeField] private LayerMask enemyLayer;

    public override void Begin(Ability ability, TargetingManager manager)
    {
        PlayerController player = manager.GetComponent<PlayerController>();

        if (player != null && player.dernierMurInvoque != null)
        {
            if (player.dernierMurInvoque.TryGetComponent<ActiveWall>(out var existingWall))
            {
                existingWall.TriggerDestruction();
            }
            else
            {
                Destroy(player.dernierMurInvoque);
            }
            player.dernierMurInvoque = null;
            return;
        }

        if (currentUpgrade == SpawnObjectUpgrade.Earthquake)
        {
            ApplyEarthquake(manager.transform.position);
        }
        Vector3 spawnPos = manager.transform.position + manager.transform.forward * distanceInFront;
        spawnPos.y = manager.transform.position.y;
        Quaternion spawnRot = manager.transform.rotation;
        GameObject newObject = Instantiate(prefabToSpawn, spawnPos, spawnRot);

        if (player != null)
        {
            player.dernierMurInvoque = newObject;
        }

        if (newObject.TryGetComponent<ActiveWall>(out var wall))
        {
            wall.Initialize(player, height, width, riseSpeed, duration);
        }

        if (currentUpgrade == SpawnObjectUpgrade.ThornField)
        {
            SpawnThornField(spawnPos, newObject);
        }
        else if (currentUpgrade == SpawnObjectUpgrade.MountainEject)
        {
            EjectEnemies(spawnPos);
        }

        ability.Execute(spawnPos, manager);
    }

    private void ApplyEarthquake(Vector3 center)
    {
        Collider[] hits = Physics.OverlapSphere(center, earthquakeRadius, enemyLayer);
        foreach (var col in hits)
        {
            if (col.TryGetComponent<EnemyStatus>(out var status))
            {
                status.AppliquerRalentissement(earthquakeSlowDuration, earthquakeSlowAmount);
            }
        }
    }

    private void SpawnThornField(Vector3 center, GameObject wallParent)
    {
        if (thornVfxPrefab != null)
        {
            GameObject thorns = Instantiate(thornVfxPrefab, center, Quaternion.identity, wallParent.transform);
            Destroy(thorns, duration);
        }

        Collider[] hits = Physics.OverlapSphere(center, thornRadius, enemyLayer);
        foreach (var col in hits)
        {
            Enemy enemy = col.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                if (enemy.TryGetComponent<EnemyStatus>(out var status))
                {
                    status.AppliquerRalentissement(thornDmgDuration, 1f - thornSlowMultiplier);
                }

                enemy.StartCoroutine(ThornDoTRoutine(enemy));
            }
        }
    }

    private System.Collections.IEnumerator ThornDoTRoutine(Enemy enemy)
    {
        float timer = 0f;
        while (timer < thornDmgDuration && enemy != null)
        {
            enemy.TakeDamage(thornDmgPerSec, false, EnemyHealthCanvas.TypeDegat.Normal);
            yield return new WaitForSeconds(1.0f);
            timer += 1.0f;
        }
    }

    private void EjectEnemies(Vector3 center)
    {
        Collider[] hits = Physics.OverlapSphere(center, ejectRadius, enemyLayer);
        foreach (var col in hits)
        {
            if (col.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.AddForce(Vector3.up * ejectForce, ForceMode.Impulse);
            }
            else if (col.TryGetComponent<PlayerController>(out var p))
            {
                p.AddForce(Vector3.up * ejectForce);
            }
        }
    }
}