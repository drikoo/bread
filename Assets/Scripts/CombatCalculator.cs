using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public enum CombatStat
{
    INVALID,
    MISS,
    HIT
}

public class CombatCalulator : MonoBehaviour
{
    private float maxEvaRate = 0.8f;

    public Grid grid;
    private int k = 1;

    public static CombatCalulator Instance { get; private set; }

    private void Awake()
    {
        // 检查是否已经存在实例
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 保证全局只有一个实例
            return;
        }

        Instance = this;
    }

    public bool isEvadeSuccess(Character source, Character target)
    {
        float rate = maxEvaRate * target.stat.luck / (target.stat.luck + k * source.stat.agile);
        return dice(rate);
    }



    private bool dice(float rate)
    {
        return UnityEngine.Random.value > rate;
    }

    public int damageCalculation(Character source, Character target)
    {
        int dmg = Mathf.CeilToInt(Mathf.Max(source.stat.attack - target.stat.defense, source.stat.attack * 0.1f));
        return dmg;
    }

    public bool isInRange(Character source, Character target, Skill s)
    {
        // 1. 将世界坐标转换为网格坐标 (Vector3Int)
        Vector3Int cellA = grid.WorldToCell(source.transform.position);
        Vector3Int cellB = grid.WorldToCell(target.transform.position);

        // 2. 计算各轴差值的绝对值之和
        int distance = Mathf.Abs(cellA.x - cellB.x) + Mathf.Abs(cellA.y - cellB.y);
        return distance < s.range;
    }

    private static void RegisterEffects(Character c, List<Effect> effects)
    {
        var itemsToAdd = effects.Where(b => !c.effects.Any(a => a.effectName == b.effectName)).ToList();
        c.effects.AddRange(itemsToAdd);
    }
    public CombatStat executeCombatPipeline(Character source, Character target, Skill s)
    {
        CombatStat stat = CombatStat.INVALID;
        int dmg = 0;
        if (!isInRange(source, target, s))
        {
            stat = CombatStat.INVALID;
        }

        else if (isEvadeSuccess(source, target))
        {
            stat = CombatStat.MISS;
        }
        else
        {

            RegisterEffects(source, s.myEffects);
            RegisterEffects(target, s.targetEffects);
            if (target != null)
            {
                dmg = damageCalculation(source, target);
                target.takeDamage(dmg);
                stat = CombatStat.HIT;
            }
        }

        MyDebug.CombatLog(source, target, s, stat, dmg);
        return stat;
    }
}