using UnityEngine;
using System.Collections;

public enum TypeAmeliorationBoost
{
    Base,
    Amelioration1_Allie,
    Amelioration2_BoostAttaque
}

[CreateAssetMenu(menuName = "Abilities/Strategies/Boost/Boostms", fileName = "BoostmsStrategy")]
public class BoostmsStrategy : TargetingStrategy
{
    [Header("Boost Settings")]
    public float BoostMultiplier = 1.4f;
    public float TimeBoost = 4f;

    [Header("Upgrades")]
    public TypeAmeliorationBoost typeAmelioration = TypeAmeliorationBoost.Base;
    [SerializeField] private float porteeRechercheAllie = 10f;//amelio1

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();

        if (player == null) return;

        if (player.UseEnergy(energyCost))
        {
            targetingManager.StartCoroutine(ExecuteBoostRoutine(player, typeAmelioration));

            if (typeAmelioration == TypeAmeliorationBoost.Amelioration1_Allie)
            {
                PlayerController allieProche = TrouverAllieLePlusProche(player);
                if (allieProche != null)
                {
                    targetingManager.StartCoroutine(ExecuteBoostRoutine(allieProche, TypeAmeliorationBoost.Base));
                }
            }
        }
    }

    private IEnumerator ExecuteBoostRoutine(PlayerController playerTarget, TypeAmeliorationBoost amelioActive)
    {
        playerTarget.AppliquerBoostVitesse(BoostMultiplier);
        playerTarget.ActiverVisuelBoost(true);

        ChaCha chacha = playerTarget as ChaCha;

        if (amelioActive == TypeAmeliorationBoost.Amelioration2_BoostAttaque && chacha != null)
        {
            chacha.estEnBoostAttaque = true;
        }

        yield return new WaitForSeconds(TimeBoost);

        if (playerTarget != null)
        {
            playerTarget.AppliquerBoostVitesse(1f);
            playerTarget.ActiverVisuelBoost(false);

            if (chacha != null)
            {
                chacha.estEnBoostAttaque = false;
            }
        }
    }

    private PlayerController TrouverAllieLePlusProche(PlayerController lanceur)
    {
        PlayerController[] tousLesJoueurs = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        PlayerController plusProche = null;
        float distanceMin = porteeRechercheAllie;

        foreach (PlayerController j in tousLesJoueurs)
        {
            if (j == lanceur) continue;

            float distance = Vector3.Distance(lanceur.transform.position, j.transform.position);
            if (distance < distanceMin)
            {
                distanceMin = distance;
                plusProche = j;
            }
        }

        return plusProche;
    }
}