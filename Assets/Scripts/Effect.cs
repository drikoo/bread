using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Effect : ScriptableObject
{
    public void onApply(Character target){}
    public CharStat deltaStat;
    public string effectName;

    public class ArmorBreak : Effect
    {

        public new CharStat deltaStat = new CharStat(defense: -10);

    }
}