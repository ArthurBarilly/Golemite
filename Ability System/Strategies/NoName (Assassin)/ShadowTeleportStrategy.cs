using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/ShadowTeleport", fileName = "ShadowTeleportStrategy")]
public class ShadowTeleportStrategy : TargetingStrategy
{
    public enum ShadowUpgrade
    {
        None,
        StealthInvincible,
        GuaranteedCrit
    }

    [Header("Upgrade Mode")]
    [SerializeField] private ShadowUpgrade currentUpgrade = ShadowUpgrade.None;

    [Header("Settings")]
    [SerializeField] private float maxMarkDuration = 8f;
    [SerializeField] private float transparencyAlpha = 0.3f;
    [SerializeField] private GameObject teleportVfxPrefab;

    public override void Begin(Ability ability, TargetingManager manager)
    {
        PlayerController player = manager.GetComponent<PlayerController>() ?? manager.GetComponentInParent<PlayerController>();
        if (player == null) return;

        if (player.dernierMurInvoque != null && player.dernierMurInvoque.CompareTag("ShadowMark"))
        {
            TeleportBackToMark(player);
            return;
        }

        if (!player.UseEnergy(energyCost)) return;

        Vector3 startPosition = player.transform.position;

        GameObject markObject = new GameObject("ShadowMark_Point");
        markObject.tag = "ShadowMark";
        markObject.transform.position = startPosition;
        player.dernierMurInvoque = markObject;

        if (currentUpgrade == ShadowUpgrade.StealthInvincible)
        {
            ApplyStealthAndInvincibility(player);
        }

        player.StartCoroutine(ExpirationRoutine(player, markObject, maxMarkDuration));

        ability.Execute(startPosition, manager);
    }

    private void TeleportBackToMark(PlayerController player)
    {
        Vector3 targetPos = player.dernierMurInvoque.transform.position;

        if (teleportVfxPrefab != null)
        {
            Instantiate(teleportVfxPrefab, player.transform.position, Quaternion.identity);
            Instantiate(teleportVfxPrefab, targetPos, Quaternion.identity);
        }

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.position = targetPos;
        if (cc != null) cc.enabled = true;

        CleanUpEffects(player);
    }

    private void ApplyStealthAndInvincibility(PlayerController player)
    {
        if (player.TryGetComponent<PlayerStatus>(out var status))
        {
            status.CmdSetInvincible(true);
        }

        SetPlayerAlpha(player, transparencyAlpha);

        player.StartCoroutine(CancelStealthOnAttackRoutine(player));
    }

    private IEnumerator CancelStealthOnAttackRoutine(PlayerController player)
    {
        while (player != null && player.dernierMurInvoque != null)
        {
            if (player.input != null && player.input.playerInput != null)
            {
                if (player.input.playerInput.actions["MainAction"].WasPressedThisFrame())
                {
                    break;
                }
            }
            yield return null;
        }

        if (player != null)
        {
            if (player.TryGetComponent<PlayerStatus>(out var status))
            {
                status.CmdSetInvincible(false);
            }
            SetPlayerAlpha(player, 1.0f);
        }
    }

    private IEnumerator ExpirationRoutine(PlayerController player, GameObject markObj, float duration)
    {
        yield return new WaitForSeconds(duration);

        if (player != null && player.dernierMurInvoque == markObj)
        {
            CleanUpEffects(player);
        }
    }

    private void CleanUpEffects(PlayerController player)
    {
        if (player.TryGetComponent<PlayerStatus>(out var status))
        {
            status.CmdSetInvincible(false);
        }

        SetPlayerAlpha(player, 1.0f);

        if (player.dernierMurInvoque != null)
        {
            Destroy(player.dernierMurInvoque);
            player.dernierMurInvoque = null;
        }
    }

    private void SetPlayerAlpha(PlayerController player, float alpha)
    {
        Renderer[] renderers = player.GetComponentsInChildren<Renderer>();
        foreach (var rend in renderers)
        {
            foreach (var mat in rend.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    Color c = mat.color;
                    c.a = alpha;
                    mat.color = c;
                }
            }
        }
    }

    public bool IsGuaranteedCritActive(PlayerController player)
    {
        return currentUpgrade == ShadowUpgrade.GuaranteedCrit && player.dernierMurInvoque != null && player.dernierMurInvoque.CompareTag("ShadowMark");
    }
}