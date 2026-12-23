using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingSystem : MonoBehaviour
{
    [Header("Data")]
    public List<BuildData> buildDataList = new List<BuildData>();
    public LayerMask buildableLayer;
    public Transform cam;

    [Header("Grid")]
    public float offset = 6.0f;
    public float gridSize = 5.0f;

    [Header("Ressources joueur")]
    public int playerWood = 500;
    public int playerStone = 100;
    public int playerMetal = 50;

    [Header("Etat joueur")]
    public bool isBuilding = false;
    public bool isDecorationMode = false;
    public bool isDeleteMode = false;
    private int currentBuildingIndex = 0;
    private buildObjects currentObject;
    private Vector3 currentPos;
    private Vector3 currentRot;
    private Transform currentPreview;
    private RaycastHit hit;

    [Header("UnBuild")]
    public Material deleteMaterial;
    private GameObject currentTargetDelete;
    private Dictionary<Renderer, Material[]> originalMaterials = new Dictionary<Renderer, Material[]>();

    [Header("Autre")]
    public PlayerInput playerInput;

    public List<buildObjects> buildObjects
    {
        get
        {
            List<buildObjects> combinedList = new List<buildObjects>();
            foreach (var data in buildDataList)
            {
                if (data != null && data.buildObjects != null)
                {
                    combinedList.AddRange(data.buildObjects);
                }
            }
            return combinedList;
        }
    }

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
        if (buildObjects.Count > 0) SelectBuilding(0);
    }

    void Update()
    {
        if (isDeleteMode)
        {
            UpdateDeleteSelection();
            if (playerInput.actions["MainAction"].WasPressedThisFrame())
            {
                DeleteCurrentTarget();
            }
            return;
        }

        if (!isBuilding || currentPreview == null) return;

        UpdatePreviewPosition();
        HandleInputs();
    }

    public void ToggleDeleteMode()
    {
        isDeleteMode = !isDeleteMode;
        if (isDeleteMode)
        {
            isBuilding = false;
            if (currentPreview != null) currentPreview.gameObject.SetActive(false);
        }
        else
        {
            ClearDeleteSelection();
            isBuilding = true;
            if (currentPreview != null) currentPreview.gameObject.SetActive(true);
        }
    }

    private void UpdateDeleteSelection()
    {
        int targetLayer = LayerMask.NameToLayer("Buildable");

        if (Physics.Raycast(cam.position, cam.forward, out hit, 10f, buildableLayer))
        {
            GameObject hitObj = hit.transform.gameObject;

            if (hitObj.layer == targetLayer)
            {
                if (hitObj.GetComponentInChildren<Camera>() != null || hitObj.CompareTag("Player") || hitObj == this.gameObject)
                {
                    ClearDeleteSelection();
                    return;
                }

                if (currentTargetDelete != hitObj)
                {
                    ClearDeleteSelection();
                    currentTargetDelete = hitObj;
                    ApplyDeleteMaterial(currentTargetDelete);
                }
            }
            else
            {
                ClearDeleteSelection();
            }
        }
        else
        {
            ClearDeleteSelection();
        }
    }

    private void ApplyDeleteMaterial(GameObject target)
    {
        originalMaterials.Clear();
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();

        foreach (var rend in renderers)
        {
            originalMaterials[rend] = rend.sharedMaterials;
            Material[] redMats = new Material[rend.sharedMaterials.Length];
            for (int i = 0; i < redMats.Length; i++)
            {
                redMats[i] = deleteMaterial;
            }
            rend.materials = redMats;
        }
    }

    private void ClearDeleteSelection()
    {
        if (currentTargetDelete == null) return;

        foreach (var kvp in originalMaterials)
        {
            if (kvp.Key != null)
            {
                kvp.Key.materials = kvp.Value;
            }
        }

        originalMaterials.Clear();
        currentTargetDelete = null;
    }

    private void DeleteCurrentTarget()
    {
        if (currentTargetDelete != null)
        {
            GameObject toDestroy = currentTargetDelete;

            BuiltPiece piece = toDestroy.GetComponent<BuiltPiece>();
            if (piece != null && piece.pieceData != null)
            {
                RefundResources(piece.pieceData);
            }

            ClearDeleteSelection();
            Destroy(toDestroy);
        }
    }

    private void RefundResources(buildObjects obj)
    {
        switch (obj.material)
        {
            case materialType.Wood: playerWood += obj.cost; break;
            case materialType.Stone: playerStone += obj.cost; break;
            case materialType.Metal: playerMetal += obj.cost; break;
        }
    }

    private void UpdatePreviewPosition()
    {
        int savedLayer = currentPreview.gameObject.layer;
        currentPreview.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");

        if (Physics.Raycast(cam.position, cam.forward, out hit, 10f, buildableLayer))
        {
            if (hit.transform != this.transform)
            {
                currentPreview.gameObject.SetActive(true);

                if (isDecorationMode || (currentObject != null && currentObject.isDecoration))
                {
                    currentPos = hit.point;
                    currentPreview.position = currentPos;
                    currentPreview.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * Quaternion.Euler(currentRot);
                }
                else
                {
                    currentPos = hit.point - Vector3.one * offset;
                    currentPos /= gridSize;
                    currentPos = new Vector3(Mathf.Round(currentPos.x), Mathf.Round(currentPos.y), Mathf.Round(currentPos.z));
                    currentPos *= gridSize;
                    currentPos += Vector3.one * offset;

                    currentPreview.position = currentPos;
                    currentPreview.localEulerAngles = currentRot;
                }
            }
        }
        else
        {
            currentPreview.gameObject.SetActive(false);
        }

        currentPreview.gameObject.layer = savedLayer;
    }

    private void HandleInputs()
    {
        if (playerInput.actions["BuildRotation"].WasPressedThisFrame()) currentRot += new Vector3(0, 90, 0);
        if (playerInput.actions["MainAction"].WasPressedThisFrame()) Build();

        float scroll = playerInput.actions["SelectBuilding"].ReadValue<float>();
        if (scroll > 0f) NextBuilding();
        else if (scroll < 0f) PreviousBuilding();
    }

    public bool HasEnoughResources(buildObjects obj)
    {
        if (obj == null) return false;
        return obj.material switch
        {
            materialType.Wood => playerWood >= obj.cost,
            materialType.Stone => playerStone >= obj.cost,
            materialType.Metal => playerMetal >= obj.cost,
            _ => true
        };
    }

    public void SelectBuilding(int index)
    {
        List<buildObjects> availableObjects = buildObjects;
        if (index < 0 || index >= availableObjects.Count) return;

        currentBuildingIndex = index;
        currentObject = availableObjects[currentBuildingIndex];

        if (currentPreview != null) Destroy(currentPreview.gameObject);

        GameObject curPrev = Instantiate(currentObject.preview, currentPos, Quaternion.Euler(currentRot));
        currentPreview = curPrev.transform;
    }

    public void Build()
    {
        if (currentPreview == null || !currentPreview.gameObject.activeSelf) return;
        if (!HasEnoughResources(currentObject)) return;

        PreviewObject po = currentPreview.GetComponent<PreviewObject>();
        if (po != null && po.IsBuildable)
        {
            switch (currentObject.material)
            {
                case materialType.Wood: playerWood -= currentObject.cost; break;
                case materialType.Stone: playerStone -= currentObject.cost; break;
                case materialType.Metal: playerMetal -= currentObject.cost; break;
            }

            GameObject newBuild = Instantiate(currentObject.build, currentPos, currentPreview.rotation);

            BuiltPiece piece = newBuild.GetComponent<BuiltPiece>();
            if (piece == null) piece = newBuild.AddComponent<BuiltPiece>();
            piece.pieceData = currentObject;
        }
    }

    public void NextBuilding()
    {
        int total = buildObjects.Count;
        if (total == 0) return;
        SelectBuilding((currentBuildingIndex + 1) % total);
    }

    public void PreviousBuilding()
    {
        int total = buildObjects.Count;
        if (total == 0) return;
        SelectBuilding((currentBuildingIndex - 1 + total) % total);
    }

    public buildObjects GetCurrentObject() => currentObject;
}