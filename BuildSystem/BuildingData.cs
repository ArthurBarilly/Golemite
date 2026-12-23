using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewBuildData", menuName = "Building/Build Data")]
public class BuildData : ScriptableObject
{
    public List<buildObjects> buildObjects = new List<buildObjects>();
}

public enum objectsorts
{
    foundation, halffoundation, foundationtriangle,
    wall, halfwall, walltriangleUp, walltriangleDown,
    floor, halfloor, floortriangle,
    roof, rooftriangle,
    door, bigdoor, window, window2,
    decoration
}

public enum MCFace { None, Up, Down, North, Sud, East, West }
public enum materialType { Wood, Stone, Metal, Glass, Plastic }

[System.Serializable]
public class buildObjects
{
    public string name;
    public Sprite icon;
    public GameObject preview;
    public GameObject build;
    public objectsorts sort;
    public materialType material;
    public int cost;
    public bool isDecoration;
}