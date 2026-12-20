using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityUtils;
using Object = UnityEngine.Object;

[CreateAssetMenu(menuName = "Abilities/Ability Asset", fileName = "New Ability")]
[Serializable]
public class Ability : ScriptableObject
{
    [Header("Parametres")]
    public string abilityName;
    public Sprite abilityIcon;
    public float cooldown = 5f;
    public string description = "ceci est une description par defaut";

    [Header("Audio Settings")]
    public AudioClip castSfx;
    public AudioMixerGroup sfxMixerGroup;

    [Header("Voicelines")]
    public AudioClip[] characterVoiceLines;
    public AudioMixerGroup voiceMixerGroup;

    [Header("Effects")]
    public GameObject castVfx;
    public GameObject runningVfx;

    [SerializeReference] public List<IEffectFactory> effects = new();

    [Header("Targeting")]
    [SerializeReference] TargetingStrategy targetingStrategy;

    public virtual void Target(TargetingManager targetingManager)
    {
        if (targetingStrategy != null)
        {
            if (targetingStrategy.CanUse(targetingManager.gameObject))
            {
                targetingStrategy.Begin(this, targetingManager);
            }
            else
            {
                Debug.Log($"Pas les conditions d'utilisations pour {abilityName}");
            }
        }
    }

    public virtual void Execute(IDamageable target)
    {
        if (target == null) return;

        HandleVFX(target);

        foreach (var factory in effects)
        {
            if (factory is IEffectFactory<IDamageable> damageableFactory)
            {
                var runtimeEffect = damageableFactory.Create();
                target.ApplyEffect(runtimeEffect);
            }
        }
    }

    public virtual void Execute(Vector3 position, TargetingManager manager)
    {
        if (castVfx != null)
        {
            GameObject vfx = Instantiate(castVfx, position, Quaternion.identity);
            Destroy(vfx, 3f);
        }
    }

    void HandleVFX(IDamageable target)
    {
        var targetMb = target as MonoBehaviour;
        if (targetMb == null) return;

        if (runningVfx != null)
        {
            var vfxInstance = Object.Instantiate(runningVfx, targetMb.transform);
            targetMb.StartCoroutine(StopVFXAfterTime(vfxInstance, 3f));
        }
    }

    private IEnumerator StopVFXAfterTime(GameObject vfx, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (vfx != null)
        {
            var ps = vfx.GetComponentInChildren<ParticleSystem>();
            if (ps != null)
            {
                ps.Stop();
                Object.Destroy(vfx, 2f);
            }
            else
            {
                Object.Destroy(vfx);
            }
        }
    }
}