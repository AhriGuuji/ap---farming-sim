using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NPCData", menuName = "Scriptable Objects/NPCData")]
public class NPCData : ScriptableObject
{
    public string Name;
    public int Points;
    public List<Gift> Favourites;
    public List<Gift> Dislikes;
}