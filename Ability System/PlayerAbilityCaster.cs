using UnityEngine;
using System.Collections.Generic;
using Mirror;

[RequireComponent(typeof(TargetingManager))]
[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerAbilityCaster : NetworkBehaviour
{
    public Ability[] hotbar;
    public TargetingManager targetingManager;

    [Header("Audio Joueur")]
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioSource voiceAudioSource;

    private PlayerInputHandler inputHandler;
    private Dictionary<Ability, float> cooldowns = new Dictionary<Ability, float>();
    private Dictionary<Ability, int> abilityCastCounts = new Dictionary<Ability, int>();
    private PlayerFactionManager factionManager;

    void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        targetingManager = GetComponent<TargetingManager>();
        factionManager = GetComponent<PlayerFactionManager>();

        AudioSource[] sources = GetComponents<AudioSource>();
        if (sfxAudioSource == null) sfxAudioSource = sources.Length > 0 ? sources[0] : gameObject.AddComponent<AudioSource>();
        if (voiceAudioSource == null) voiceAudioSource = sources.Length > 1 ? sources[1] : gameObject.AddComponent<AudioSource>();

        sfxAudioSource.spatialBlend = 0f;
        voiceAudioSource.spatialBlend = 0f;
    }

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();

        SpellBarUI barreSorts = FindObjectOfType<SpellBarUI>();
        if (barreSorts != null)
        {
            barreSorts.InitialiserBarreSorts(this);
        }
    }

    void OnEnable()
    {
        inputHandler.OnAbilityTriggered += HandleAbilityInput;
    }

    void OnDisable()
    {
        inputHandler.OnAbilityTriggered -= HandleAbilityInput;
    }

    void HandleAbilityInput(int index)
    {
        if (index < 0 || index >= hotbar.Length) return;

        Ability ability = hotbar[index];
        if (ability == null) return;

        if (cooldowns.ContainsKey(ability) && Time.time < cooldowns[ability])
        {
            return;
        }

        Cast(ability);
        cooldowns[ability] = Time.time + ability.cooldown;
    }

    void Cast(Ability ability)
    {
        ability.Target(targetingManager);
        if (!abilityCastCounts.ContainsKey(ability))
        {
            abilityCastCounts[ability] = 0;
        }
        int currentCast = abilityCastCounts[ability];
        PlayAbilityAudio(ability, currentCast);

        if (ability is TwoPhaseAbility twoPhase && twoPhase.estEnPhase2)
        {
            abilityCastCounts[ability] = 1;
        }
        else
        {
            abilityCastCounts[ability] = 0;
        }
    }

    private void PlayAbilityAudio(Ability ability, int castIndex)
    {
        if (ability is TwoPhaseAbility twoPhase)
        {
            AudioClip[] currentVoiceLines = (castIndex == 0) ? twoPhase.phase1VoiceLines : twoPhase.phase2VoiceLines;
            if (PlayRandomVoice(currentVoiceLines, twoPhase.voiceMixerGroup)) return;
        }

        if (PlayRandomVoice(ability.characterVoiceLines, ability.voiceMixerGroup)) return;
        if (ability.castSfx != null)
        {
            if (sfxAudioSource != null)
            {
                if (ability.sfxMixerGroup != null) sfxAudioSource.outputAudioMixerGroup = ability.sfxMixerGroup;
                sfxAudioSource.PlayOneShot(ability.castSfx);
            }
        }
    }

    private bool PlayRandomVoice(AudioClip[] clips, UnityEngine.Audio.AudioMixerGroup mixerGroup)
    {
        if (clips != null && clips.Length > 0 && voiceAudioSource != null)
        {
            AudioClip chosenClip = clips[Random.Range(0, clips.Length)];
            if (chosenClip != null)
            {
                if (mixerGroup != null) voiceAudioSource.outputAudioMixerGroup = mixerGroup;
                voiceAudioSource.PlayOneShot(chosenClip);
                return true;
            }
        }
        return false;
    }

    public float GetRemainingCooldown(Ability ability)
    {
        if (cooldowns.ContainsKey(ability))
        {
            return Mathf.Max(0, cooldowns[ability] - Time.time);
        }
        return 0;
    }

    public void AppliquerEffetsElementairesCapacite(Enemy ennemi)
    {
        if (factionManager == null || ennemi == null) return;

        List<TypeElement> elementsActifs = factionManager.GetElementsActifs();

        foreach (TypeElement typeActif in elementsActifs)
        {
            int niveau = factionManager.GetNiveauElement(typeActif);
            if (niveau >= 2)
            {
                if (ennemi.gameObject.TryGetComponent<EnemyStatus>(out var enemyStatus))
                {
                    //enemyStatus.RecevoirImpactElementaire(typeActif, niveau, GetComponent<Rupert>()); refaire methode elementaires
                }
            }
        }
    }
}