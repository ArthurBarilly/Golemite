using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ZiplineController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private LineRenderer lineRenderer;

    [Header("Zipline Settings")]
    [SerializeField] private float travelSpeed = 18f;
    [SerializeField] private float interactRadius = 3f;

    private Vector3 pointA;
    private Vector3 pointB;
    private bool isInitialized = false;

    private HashSet<PlayerController> activeUsers = new HashSet<PlayerController>();

    public void SetupZipline(Vector3 start, Vector3 end)
    {
        pointA = start;
        pointB = end;
        isInitialized = true;

        if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, pointA);
            lineRenderer.SetPosition(1, pointB);
        }
    }

    private void Update()
    {
        if (!isInitialized) return;
        PlayerController[] players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);

        foreach (var player in players)
        {
            if (activeUsers.Contains(player)) continue;
            if (player.input == null || player.input.playerInput == null) continue;

            float distToA = Vector3.Distance(player.transform.position, pointA);
            float distToB = Vector3.Distance(player.transform.position, pointB);

            if (distToA <= interactRadius || distToB <= interactRadius)
            {
                if (player.input.playerInput.actions["Interact"].WasPressedThisFrame())
                {
                    Vector3 targetStart = (distToA < distToB) ? pointA : pointB;
                    Vector3 targetEnd = (distToA < distToB) ? pointB : pointA;

                    StartCoroutine(RideZiplineRoutine(player, targetStart, targetEnd));
                }
            }
        }
    }

    private IEnumerator RideZiplineRoutine(PlayerController player, Vector3 startPos, Vector3 endPos)
    {
        activeUsers.Add(player);

        player.DefinirVolGrappin(true);

        CharacterController cc = player.GetComponent<CharacterController>();
        Rigidbody rb = player.GetComponent<Rigidbody>();
        Vector3 offset = Vector3.down * 1.0f;
        player.transform.position = startPos + offset;

        float totalDistance = Vector3.Distance(startPos, endPos);
        float currentDistance = 0f;

        while (currentDistance < totalDistance)
        {
            currentDistance += travelSpeed * Time.deltaTime;
            float t = Mathf.Clamp01(currentDistance / totalDistance);

            Vector3 nextPosition = Vector3.Lerp(startPos, endPos, t) + offset;
            Vector3 step = nextPosition - player.transform.position;

            if (cc != null && cc.enabled)
            {
                cc.Move(step);
            }
            else if (rb != null)
            {
                rb.MovePosition(nextPosition);
            }
            else
            {
                player.transform.position = nextPosition;
            }

            yield return null;
        }

        player.DefinirVolGrappin(false);
        activeUsers.Remove(player);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(pointA, interactRadius);
        Gizmos.DrawWireSphere(pointB, interactRadius);
    }
}