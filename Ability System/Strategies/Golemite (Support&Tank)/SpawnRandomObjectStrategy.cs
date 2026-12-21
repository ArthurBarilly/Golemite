using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/SpawnRandomObject")]
public class SpawnRandomObjectStrategy : TargetingStrategy
{
    [Header("Settings")]
    public GameObject[] prefabsToSpawn;
    public float distanceInFront = 3f;
    public float height = 5f;
    public float riseSpeed = 3f;

    public override void Begin(Ability ability, TargetingManager manager)
    {
        if (prefabsToSpawn == null || prefabsToSpawn.Length == 0) return;

        PlayerController player = manager.GetComponent<PlayerController>();

        if (player != null && player.dernierMurInvoque != null)
        {
            Destroy(player.dernierMurInvoque);
            player.dernierMurInvoque = null;
        }

        int randomIndex = Random.Range(0, prefabsToSpawn.Length);
        GameObject selectedPrefab = prefabsToSpawn[randomIndex];
        Vector3 spawnPos = manager.transform.position + manager.transform.forward * distanceInFront;
        spawnPos.y = manager.transform.position.y;

        Quaternion spawnRot = manager.transform.rotation;
        GameObject newObject = Instantiate(selectedPrefab, spawnPos, spawnRot);

        if (player != null)
        {
            player.dernierMurInvoque = newObject;
        }

        if (newObject.TryGetComponent<SummonableThrowable>(out var throwable))
        {
            throwable.Initialize(player, height, riseSpeed);
        }

        ability.Execute(spawnPos, manager);
    }
}