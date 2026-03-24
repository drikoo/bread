using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class FoodLabel : MonoBehaviour
{
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;
    [SerializeField] private string description;
    [SerializeField] public CharStat deltaStat;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public string Description => description;
}
