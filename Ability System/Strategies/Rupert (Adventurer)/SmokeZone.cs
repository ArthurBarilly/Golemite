using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class SmokeZone : MonoBehaviour
{
    private float duration = 2f;
    private List<PlayerController> playersInSmoke = new List<PlayerController>();

    public void Setup(float zoneDuration)
    {
        duration = zoneDuration;
        Destroy(gameObject, duration);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>() ?? other.GetComponentInParent<PlayerController>();
        if (player != null && !playersInSmoke.Contains(player))
        {
            playersInSmoke.Add(player);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>() ?? other.GetComponentInParent<PlayerController>();
        if (player != null && playersInSmoke.Contains(player))
        {
            SetPlayerInvincible(player, false);
            playersInSmoke.Remove(player);
        }
    }

    private void Update()
    {
        for (int i = playersInSmoke.Count - 1; i >= 0; i--)
        {
            PlayerController player = playersInSmoke[i];

            if (player == null)
            {
                playersInSmoke.RemoveAt(i);
                continue;
            }
            if (HasPlayerAttacked(player))
            {
                SetPlayerInvincible(player, false);
                playersInSmoke.RemoveAt(i);
            }
            else
            {
                SetPlayerInvincible(player, true);
            }
        }
    }

    private bool HasPlayerAttacked(PlayerController player)
    {
        if (player.TryGetComponent<PlayerInput>(out var input))
        {
            var attackAction = input.actions["MainAction"];
            return attackAction != null && attackAction.WasPressedThisFrame();
        }
        return false;
    }

    private void SetPlayerInvincible(PlayerController player, bool state)
    {
        if (player.TryGetComponent<PlayerStatus>(out var status))
        {
            status.isInvincible = state;
        }
    }

    private void OnDestroy()
    {
        foreach (var player in playersInSmoke)
        {
            if (player != null)
            {
                SetPlayerInvincible(player, false);
            }
        }
    }
}