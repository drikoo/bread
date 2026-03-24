using UnityEngine;

public enum CombatStatV
{
    无效,MISS,命中
}
public class MyDebug
{
    public static void CombatLog(Character source,Character target,Skill skill,CombatStat ret,int dmg)
    {
        
        string s = string.Format("[战斗] {0}用{1}攻击了{2}, {3}。{2}受到{4}点伤害",
                    source.name,skill.name,target.name,((CombatStatV)ret).ToString(),dmg);
        Debug.Log(s);
    }
}