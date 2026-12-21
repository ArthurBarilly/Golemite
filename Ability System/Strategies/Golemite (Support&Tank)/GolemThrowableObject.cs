using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GolemThrowableObject : MonoBehaviour
{
    private bool isStone = true;

    [Header("Nbs d'utilisations")]
    [SerializeField] private int maxUses = 3;
    private int currentUses = 0;
    [SerializeField] private GameObject crackEffectVFX;

    [Header("Stone settings")]
    public float stoneDamage = 10f;
    public float rootDuration = 1.2f;
    public float shockwaveRadius = 5f;

    [Header("Wood settings")]
    public float woodDamage = 15f;
    public float thornDamagePerTick = 3f;
    public float tickInterval = 1f;
    public int totalTicks = 3;
    public float slowDuration = 2.4f;
    public float slowFactor = 0.8f;

    private bool isThrown = false;
    private bool hasTriggeredImpact = false;
    private Renderer objectRenderer;

    private void Awake()
    {
        objectRenderer = GetComponentInChildren<Renderer>();
    }

    public void SetElementType(bool isStoneType)
    {
        isStone = isStoneType;
    }

    public void OnThrownByGolem()
    {
        isThrown = true;
        hasTriggeredImpact = false;
        Debug.Log($"[GolemThrowable] on lance :{(isStone ? "de la pierre" : "du bois")}");
    }

    private void OnCollisionEnter(Collision collision)
    {
        TriggerImpact(collision.gameObject, collision.contacts.Length > 0 ? collision.contacts[0].point : transform.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        TriggerImpact(other.gameObject, transform.position);
    }

    private void TriggerImpact(GameObject hitObject, Vector3 impactPoint)
    {
        if (!isThrown || hasTriggeredImpact) return;

        if (hitObject.CompareTag("Player") || hitObject.GetComponentInParent<PlayerController>() != null) return;

        hasTriggeredImpact = true;
        isThrown = false;
        currentUses++;

        Debug.Log($"[GolemThrowable] On l'a lancé ({currentUses}/{maxUses}) avec {hitObject.name}");

        if (isStone)
        {
            TriggerEarthquakeAoE(impactPoint);
        }
        else
        {
            Enemy enemy = hitObject.GetComponent<Enemy>() ?? hitObject.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(woodDamage, false, EnemyHealthCanvas.TypeDegat.Normal);

                if (enemy.TryGetComponent<EnemyStatus>(out var status))
                {
                    status.AppliquerCC(rootDuration);
                }
            }

            StartCoroutine(ThornZoneArea(impactPoint));
        }

        if (currentUses >= maxUses)
        {
            DestroyObject();
        }
        else
        {
            ApplyCrackVisual();
        }
    }

    private void ApplyCrackVisual()
    {
        if (crackEffectVFX != null)
        {
            Instantiate(crackEffectVFX, transform.position, Quaternion.identity, transform);
        }
        if (objectRenderer != null)
        {
            float damagePercent = (float)currentUses / maxUses;
            objectRenderer.material.color = Color.Lerp(Color.white, Color.gray, damagePercent);
        }
    }

    private void DestroyObject()
    {
        if (crackEffectVFX != null)
        {
            Instantiate(crackEffectVFX, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private void TriggerEarthquakeAoE(Vector3 center)
    {
        Collider[] hitColliders = Physics.OverlapSphere(center, shockwaveRadius);
        int enemiesHit = 0;

        foreach (var col in hitColliders)
        {
            Enemy enemy = col.GetComponent<Enemy>() ?? col.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemiesHit++;
                enemy.TakeDamage(stoneDamage, false, EnemyHealthCanvas.TypeDegat.CC);

                if (enemy.TryGetComponent<EnemyStatus>(out var status))
                {
                    status.AppliquerRalentissement(slowFactor, slowDuration);
                }
            }
        }
    }

    private IEnumerator ThornZoneArea(Vector3 center)
    {
        for (int i = 0; i < totalTicks; i++)
        {
            yield return new WaitForSeconds(tickInterval);

            Collider[] enemiesInThorns = Physics.OverlapSphere(center, shockwaveRadius * 0.7f);
            foreach (var col in enemiesInThorns)
            {
                Enemy enemy = col.GetComponent<Enemy>() ?? col.GetComponentInParent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(thornDamagePerTick, true, EnemyHealthCanvas.TypeDegat.Brulure);
                }
            }
        }
    }
    public void SetCrackVFX(GameObject vfx)
    {
        crackEffectVFX = vfx;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, shockwaveRadius);
    }
}