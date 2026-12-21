using UnityEngine;

public enum TypeAmeliorationTransformation
{
    Base,
    Sorts
}

[CreateAssetMenu(menuName = "Abilities/Strategies/Transformation", fileName = "TransformationStrategy")]
public class TransformationStrategy : TargetingStrategy
{
    [Header("Upgrade")]
    public TypeAmeliorationTransformation typeAmelioration = TypeAmeliorationTransformation.Base;

    public override void Begin(Ability ability, TargetingManager targetingManager)
    {
        ChaCha chaCha = targetingManager.GetComponent<ChaCha>();

        if (chaCha != null)
        {
            chaCha.GérerTransformation(typeAmelioration);
        }
    }
}