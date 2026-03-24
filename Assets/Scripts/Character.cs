using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public enum CharacterJob {
    Warrior,    // 战士
    Mage,       // 法师
    Assassin,   // 刺客
    Medic //医疗
}

public class Character : MonoBehaviour, IDamageable
{
    [SerializeField] public List<Skill> skills;
    [SerializeField] public List<Effect> effects;
    [SerializeField] public List<FoodLabel> labels;
    [SerializeField] private CharacterJob characterJob;
    
    public CharacterJob CharacterJob => characterJob;
    public IReadOnlyList<FoodLabel> Labels => labels;
    public string displayName;
    public CharStat rawStat;
    private CharStat deltaStat;

    public CharStat stat{ get {
        return rawStat + deltaStat;
        }
    }

    public int CurrentHP => stat.HP;
    public int MaxHP => stat.maxHP;
    public int CurrentAP => stat.AP;
    public int MaxAP => stat.maxAP;
    public int CurrentSP => stat.SP;
    public int MaxSP => stat.maxSP;
    public event Action<Character> onDataChanged;

    void Awake()
    {
        reCalcStats(); // ensure deltaStat reflects any preassigned labels before first use
    }

    void Start()
    {
        Vector3Int cellPosition = GridSingleton.Instance.WorldToCell(transform.position);
        
        // 2. 获取该格子中心的世界坐标
        Vector3 centerPos = GridSingleton.Instance.GetCellCenterWorld(cellPosition);
        
        // 3. 将物体移动到中心
        transform.position = centerPos;
    }
    public void takeDamage(int damage)
    {
        rawStat.HP -= damage;
        if (stat.HP <= 0)
        {
            die();
            return;
        }
        onDataChanged?.Invoke(this);
    }
    
    public void executeSkill(Character target,Skill s)
    {
       var ret = CombatCalulator.Instance.executeCombatPipeline(this,target,s);
       onDataChanged?.Invoke(this);
    }

    public void die()
    {
        Console.WriteLine(gameObject.name + "死了");
        onDataChanged?.Invoke(this);
        Debug.Log(this.gameObject);
    }
    public void reCalcStats()
    {
        deltaStat = new CharStat();
        if (labels == null || labels.Count == 0) return;
        foreach (var label in labels)
        {
            deltaStat += label.deltaStat;
        }
    }

    public bool CanMove(int cost = 1)
    {
        int safeCost = Mathf.Max(0, cost);
        return stat.AP >= safeCost;
    }

    public bool canMove => CanMove();
    public void refresh()
    {
        onDataChanged?.Invoke(this);
    }

    public bool TryAddLabel(FoodLabel label, int maxLabels = 4)
    {
        if (label == null)
        {
            return false;
        }

        if (labels == null)
        {
            labels = new List<FoodLabel>();
        }

        if (labels.Count >= maxLabels)
        {
            return false;
        }

        labels.Add(label);
        reCalcStats();
        onDataChanged?.Invoke(this);

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        if (PrefabUtility.IsPartOfPrefabAsset(gameObject))
        {
            PrefabUtility.SavePrefabAsset(gameObject);
        }
#endif
        return true;
    }

    public FoodLabel RemoveLabelAt(int index)
    {
        if (labels == null || index < 0 || index >= labels.Count)
        {
            return null;
        }

        var removed = labels[index];
        labels.RemoveAt(index);
        reCalcStats();
        onDataChanged?.Invoke(this);

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        if (PrefabUtility.IsPartOfPrefabAsset(gameObject))
        {
            PrefabUtility.SavePrefabAsset(gameObject);
        }
#endif
        return removed;
    }
}
