using System.Collections.Generic;
using UnityEngine;

public class PreviewObject : MonoBehaviour
{
    [Header("Detection")]
    public List<Collider> col = new List<Collider>();

    public bool useProximityCheck = true;
    public float proximityRadius = 1.5f;
    public LayerMask proximityLayer = 1 << 10;

    public objectsorts sort;
    public Material green;
    public Material red;
    public bool IsBuildable { get; private set; }
    public bool second;
    public PreviewObject childCol;
    public Transform graphics;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 10)
        {
            if (!col.Contains(other))
            {
                col.Add(other);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 10)
        {
            col.Remove(other);
        }
    }

    private void Update()
    {
        UpdateBuildableStatus();
        if (!second)
        {
            ApplyMaterials();
        }
    }

    private void UpdateBuildableStatus()
    {
        if (useProximityCheck)
        {
            RefreshProximityColliders();
        }

        if (sort == objectsorts.foundation)
        {
            IsBuildable = (col.Count == 0);
        }
        else
        {
            IsBuildable = (col.Count > 0);
        }
    }

    private void RefreshProximityColliders()
    {
        col.Clear();

        Collider[] hits = Physics.OverlapSphere(transform.position, proximityRadius, proximityLayer);
        foreach (var h in hits)
        {
            if (h != null && h.gameObject != this.gameObject)
            {
                col.Add(h);
            }
        }
    }

    private void ApplyMaterials()
    {
        if (graphics == null) return;

        Material targetMat = IsBuildable ? green : red;

        Renderer[] renderers = graphics.GetComponentsInChildren<Renderer>(true);
        foreach (var rend in renderers)
        {
            rend.material = targetMat;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!useProximityCheck) return;
        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, proximityRadius);
    }
}