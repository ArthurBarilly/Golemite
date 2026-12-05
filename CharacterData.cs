using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterInfo", menuName = "Character Info")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public Sprite characterSprite;
    public Sprite characterSquareIcon;
    public Sprite roleIcon;
    [TextArea(3, 5)] public string characterDescription;

    public Sprite PassiveSprite;
    public string PassiveName;
    [TextArea(3, 5)] public string PassiveDescription;

    [Header("Arbres de Compétences (3 ou 4 branches)")]
    public AbilityBranchData[] spellBranches = new AbilityBranchData[3];
}