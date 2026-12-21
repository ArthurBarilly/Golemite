using UnityEngine;

public class WeaponProjectile : MonoBehaviour
{
    private Transform cibleEnnemi;
    private Vector3 directionSecours;
    private float vitesse;
    private float degats;
    private bool aUneCible = false;

    public void Initialiser(Transform ennemi, Vector3 directionJoueur, float vitesseVol, float degatsAInfliger)
    {
        vitesse = vitesseVol;
        degats = degatsAInfliger;

        if (ennemi != null)
        {
            cibleEnnemi = ennemi;
            aUneCible = true;
        }
        else
        {
            directionSecours = directionJoueur;
            aUneCible = false;
        }

        Destroy(gameObject, 2f);
    }

    void Update()
    {
        if (aUneCible)
        {
            if (cibleEnnemi == null)
            {
                aUneCible = false;
                directionSecours = transform.forward;
                return;
            }

            Vector3 positionCible = cibleEnnemi.position + Vector3.up * 0.8f;
            transform.position = Vector3.MoveTowards(transform.position, positionCible, vitesse * Time.deltaTime);
            transform.LookAt(positionCible);

            if (Vector3.Distance(transform.position, positionCible) < 0.5f)
            {
                Enemy scriptEnnemi = cibleEnnemi.GetComponent<Enemy>();
                if (scriptEnnemi == null) scriptEnnemi = cibleEnnemi.GetComponentInParent<Enemy>();

                if (scriptEnnemi != null)
                {
                    scriptEnnemi.TakeDamage((int)degats);
                }

                Destroy(gameObject);
            }
        }
        else
        {
            transform.position += directionSecours * vitesse * Time.deltaTime;
        }
    }
}