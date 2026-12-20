using UnityEngine;
using Mirror;

public class PlayerAbilityProgression : NetworkBehaviour
{
    [Header("Slots")]
    public AbilityBranchData slot1Branch;
    public AbilityBranchData slot2Branch;
    public AbilityBranchData slot3Branch;

    [Header("Obtenus?")]
    [SyncVar(hook = nameof(OnAbility1Changed))] public bool hasAbility1 = true;
    [SyncVar(hook = nameof(OnAbility2Changed))] public bool hasAbility2 = true;
    [SyncVar(hook = nameof(OnAbility3Changed))] public bool hasAbility3 = false;

    [Header("Upgrades?")]
    [SyncVar] public bool canUpgrade1 = false;
    [SyncVar] public bool canUpgrade2 = false;
    [SyncVar] public bool canUpgrade3 = false;

    private PlayerAbilityCaster abilityCaster;

    private void Awake()
    {
        abilityCaster = GetComponent<PlayerAbilityCaster>();
    }

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        CheckInitialAbilities();
    }

    private void Update()
    {
        if (!isLocalPlayer) return;

        if (Input.GetKeyDown(KeyCode.U))
        {
            if (AbilityUpgradeUIManager.Instance != null)
            {
                AbilityUpgradeUIManager.Instance.ToggleMenu(this);
            }
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            hasAbility3 = true;
            CheckInitialAbilities();
        }
    }

    private void OnAbility1Changed(bool oldVal, bool newVal) => UpdateSlot(0, newVal, slot1Branch);
    private void OnAbility2Changed(bool oldVal, bool newVal) => UpdateSlot(1, newVal, slot2Branch);
    private void OnAbility3Changed(bool oldVal, bool newVal) => UpdateSlot(2, newVal, slot3Branch);

    private void UpdateSlot(int index, bool hasAbility, AbilityBranchData branch)
    {
        Ability defaultAbility = (hasAbility && branch != null) ? branch.defaultAbility : null;
        SetSlotAbility(index, defaultAbility);

        if (isLocalPlayer && AbilityUpgradeUIManager.Instance != null && AbilityUpgradeUIManager.Instance.IsMenuOpen())
        {
            AbilityUpgradeUIManager.Instance.OuvrirMenu(this);
        }
    }

    public void CheckInitialAbilities()
    {
        SetSlotAbility(0, (hasAbility1 && slot1Branch != null) ? slot1Branch.defaultAbility : null);
        SetSlotAbility(1, (hasAbility2 && slot2Branch != null) ? slot2Branch.defaultAbility : null);
        SetSlotAbility(2, (hasAbility3 && slot3Branch != null) ? slot3Branch.defaultAbility : null);
    }

    public void ApplyUpgrade(int slotIndex, Ability newAbility)
    {
        SetSlotAbility(slotIndex, newAbility);

        if (slotIndex == 0) canUpgrade1 = false;
        if (slotIndex == 1) canUpgrade2 = false;
        if (slotIndex == 2) canUpgrade3 = false;
    }

    private void SetSlotAbility(int slotIndex, Ability ability)
    {
        if (abilityCaster != null && slotIndex >= 0 && slotIndex < abilityCaster.hotbar.Length)
        {
            abilityCaster.hotbar[slotIndex] = ability;

            SpellBarUI barreSorts = FindObjectOfType<SpellBarUI>();
            if (barreSorts != null)
            {
                barreSorts.InitialiserBarreSorts(abilityCaster);
            }
        }
    }
}