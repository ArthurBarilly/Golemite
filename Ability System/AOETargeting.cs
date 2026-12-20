using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityUtils;
using Cinemachine;

[Serializable]
public class AOETargeting : TargetingStrategy
{
    public GameObject aoePrefab;
    public float aoeRadius = 5f;
    public LayerMask groundLayerMask = 1;

    GameObject previewInstance;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        this.ability = ability;
        this.targetingManager = targetingManager;
        
        IsTargeting = true;
        ToggleCameraOrbit(false);

        targetingManager.SetCurrentStrategy(this);

        if (aoePrefab != null)
        {
            previewInstance = UnityEngine.Object.Instantiate(aoePrefab, GetMouseWorldPosition(), Quaternion.identity);
        }

        if (targetingManager.input != null)
        {
            targetingManager.input.Click -= OnClick;
            targetingManager.input.Click += OnClick;
        }
    }

    public override void Update()
    {
        if (!IsTargeting || previewInstance == null) return;

        previewInstance.transform.position = GetMouseWorldPosition().Add(y: 0.1f);
    }

    Vector3 GetMouseWorldPosition()
    {
        if (targetingManager.cam == null) return Vector3.zero;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = targetingManager.cam.ScreenPointToRay(mousePos);
        if(Physics.Raycast(ray, out var hit, 100f, groundLayerMask))
        {
            return hit.point;
        }
        return Vector3.zero;
    }

    void ToggleCameraOrbit(bool enabled)
    {
        var brain = targetingManager.cam.GetComponent<CinemachineBrain>();
        if (brain != null)
        {
            brain.enabled = enabled;
        }
        var inputController = targetingManager.GetComponentInChildren<MonoBehaviour>();
        if (inputController != null && inputController.GetType().Name == "CinemachineInputAxisController")
        {
            inputController.enabled = enabled;
        }
    }

    public override void Cancel()
    {
        if (!IsTargeting) return;

        IsTargeting = false;
        ToggleCameraOrbit(true);

        targetingManager.ClearCurrentStrategy();

        if (previewInstance != null)
        {
            UnityEngine.Object.Destroy(previewInstance);
        }

        if (targetingManager.input != null)
        {
            targetingManager.input.Click -= OnClick;
        }
    }

    void OnClick(RaycastHit hit)
    {
        if (IsTargeting)
        {
            var targets = Physics.OverlapSphere(hit.point, aoeRadius)
                .Select(c => c.GetComponent<IDamageable>())
                .Where(t => t != null);

            foreach (var target in targets)
            {
                ability.Execute(target);
            }

            Cancel();
        }
    }
}