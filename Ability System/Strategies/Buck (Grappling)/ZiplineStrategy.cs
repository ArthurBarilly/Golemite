using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "Abilities/Strategies/Zipline", fileName = "ZiplineStrategy")]
public class ZiplineStrategy : TargetingStrategy
{
    [Header("Zipline Settings")]
    public float maxDistance = 35f;
    public LayerMask ziplineLayerMask = ~0;
    public GameObject ziplinePrefab;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>() ?? targetingManager.GetComponentInParent<PlayerController>();
        if (player == null || !player.UseEnergy(energyCost)) return;

        Camera playerCam = targetingManager.cam != null ? targetingManager.cam : Camera.main;
        if (playerCam == null) return;

        Vector3 startPoint = player.transform.position + Vector3.up * 1.5f;
        Vector3 endPoint;

        Ray cameraRay = playerCam.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(cameraRay, out RaycastHit hit, maxDistance, ziplineLayerMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.gameObject != player.gameObject && !hit.collider.transform.IsChildOf(player.transform))
            {
                endPoint = hit.point;
            }
            else
            {
                endPoint = startPoint + playerCam.transform.forward * maxDistance;
            }
        }
        else
        {
            endPoint = startPoint + playerCam.transform.forward * maxDistance;
        }

        SpawnZipline(startPoint, endPoint);
    }

    private void SpawnZipline(Vector3 start, Vector3 end)
    {
        if (ziplinePrefab == null) return;

        GameObject ziplineInstance = Instantiate(ziplinePrefab, start, Quaternion.identity);
        if (ziplineInstance.TryGetComponent<ZiplineController>(out var controller))
        {
            controller.SetupZipline(start, end);
        }
    }
}