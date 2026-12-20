using UnityEngine;

public class MeteorProjectile : MonoBehaviour
{
    private Vector3 cibleSol;
    private float valeurEffet;
    private int elementIndex;
    private float vitesse = 20f;
    private bool exploded = false;

    [SerializeField] private GameObject explosionVFX;

    public void Setup(Vector3 targetFloorPosition, float value, int element)
    {
        cibleSol = targetFloorPosition;
        valeurEffet = value;
        elementIndex = element;
        Destroy(gameObject, 5f);
    }

    private void Update()
    {
        if (exploded) return;

        transform.position = Vector3.MoveTowards(transform.position, cibleSol, vitesse * Time.deltaTime);

        if (Vector3.Distance(transform.position, cibleSol) < 0.1f)
        {
            Explode();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (exploded) return;

        if (other.CompareTag("Enemy") || (elementIndex == 3 && other.CompareTag("Player")))
        {
            Explode();
        }
    }

    private void Explode()
    {
        exploded = true;

        if (explosionVFX != null)
        {
            GameObject fx = Instantiate(explosionVFX, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, 2f);
        foreach (var col in hitColliders)
        {
            if (col.CompareTag("Enemy") && col.TryGetComponent<Enemy>(out var enemy))
            {
                enemy.TakeDamage(valeurEffet);

                if (col.TryGetComponent<EnemyStatus>(out var status))
                {
                    if (elementIndex == 0)
                    {
                        status.AppliquerCC(3f);
                    }
                    else if (elementIndex == 1)
                    {
                        status.AppliquerBrulure(2f, 5f);
                    }
                    else if (elementIndex == 2)
                    {
                        status.AppliquerRalentissement(0.3f, 4f);
                    }
                }
            }

            if (elementIndex == 3 && col.CompareTag("Player") && col.TryGetComponent<PlayerController>(out var player))
            {
                player.Regen(valeurEffet);
                Debug.Log($"[Météore Gold] Soin à {col.name}");
            }
        }

        Destroy(gameObject);
    }
}