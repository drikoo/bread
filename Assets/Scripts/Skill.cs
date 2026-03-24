using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum skillType
{
    ACTIVE,
    PASSIVE 
}
public class Skill : MonoBehaviour
{
    public string skillName;
    public string icon;
    public string description;
    public skillType skillType;

    public int APCost,HPCost,SPCost;
    public int range;
    public int damage;
    public List<Effect> myEffects, targetEffects;
}