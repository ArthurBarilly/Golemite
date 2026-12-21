using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Strategies/Tribue", fileName = "TribueStrategy")]
public class TribueStrategy : TargetingStrategy
{
    [Header("Tribue Settings")]
    public GameObject modeleEnfants;
    public float distanceDetectionEnnemi = 15f;
    public float vitesseProjection = 25f;
    public float degatsProjection = 25f;
    public float dureeFaiblesse = 4f;
    public LayerMask EnemyMask;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        PlayerController player = targetingManager.GetComponent<PlayerController>();
        if (player == null) return;

        TwoPhaseAbility twoPhaseAbility = ability as TwoPhaseAbility;

        MissileEnfant[] tousLesEnfants = FindObjectsByType<MissileEnfant>(FindObjectsSortMode.None);
        MissileEnfant enfantGauche = null;
        MissileEnfant enfantDroit = null;

        foreach (var enfant in tousLesEnfants)
        {
            if (enfant.name == "Enfant_Gauche") enfantGauche = enfant;
            if (enfant.name == "Enfant_Droit") enfantDroit = enfant;
        }

        if (enfantGauche == null && enfantDroit == null)
        {
            if (player.UseEnergy(energyCost))
            {
                Vector3 posGauche = player.transform.position + (player.transform.right * -2.5f) + (Vector3.up * 0.5f);
                Vector3 posDroit = player.transform.position + (player.transform.right * 2.5f) + (Vector3.up * 0.5f);

                GameObject g = Instantiate(modeleEnfants, posGauche, player.transform.rotation);
                g.name = "Enfant_Gauche";
                MissileEnfant mGauche = g.AddComponent<MissileEnfant>();
                mGauche.SuivreJoueur(player.transform, new Vector3(0, 0.5f, 0f), twoPhaseAbility, EnemyMask);//si -2.5 pas bien callibre par rapport au chara

                GameObject d = Instantiate(modeleEnfants, posDroit, player.transform.rotation);
                d.name = "Enfant_Droit";
                MissileEnfant mDroit = d.AddComponent<MissileEnfant>();
                mDroit.SuivreJoueur(player.transform, new Vector3(2.5f, 0.5f, 0f), twoPhaseAbility, EnemyMask);
            }
        }
        else
        {
            Collider[] ennemisProches = Physics.OverlapSphere(player.transform.position, distanceDetectionEnnemi, EnemyMask);
            Transform cibleLaPlusProche = ObtenirEnnemiLePlusProche(player.transform.position, ennemisProches);

            if (cibleLaPlusProche != null)
            {
                if (enfantGauche != null) enfantGauche.LancerSurEnnemi(cibleLaPlusProche, vitesseProjection, degatsProjection, dureeFaiblesse);
                if (enfantDroit != null) enfantDroit.LancerSurEnnemi(cibleLaPlusProche, vitesseProjection, degatsProjection, dureeFaiblesse);
            }
            else
            {
                if (twoPhaseAbility != null)
                {
                    twoPhaseAbility.ResetPhaseSansCooldown();
                }
                if (enfantGauche != null) Destroy(enfantGauche.gameObject);
                if (enfantDroit != null) Destroy(enfantDroit.gameObject);
            }
        }
    }

    private Transform ObtenirEnnemiLePlusProche(Vector3 positionJoueur, Collider[] ennemis)
    {
        Transform plusProche = null;
        float distanceMin = Mathf.Infinity;
        foreach (Collider col in ennemis)
        {
            if (col == null) continue;
            float dist = Vector3.Distance(positionJoueur, col.transform.position);
            if (dist < distanceMin) { distanceMin = dist; plusProche = col.transform; }
        }
        return plusProche;
    }
}