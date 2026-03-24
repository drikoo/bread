using System;

[Serializable] 
public struct CharStat
{
    public int maxAP, AP;
    public int maxHP, HP;
    public int maxSP, SP;
    public int attack;
    public int defense;
    public int agile;
    public int luck;

    public CharStat(
        int maxAP = 0, int AP = 0, 
        int maxHP = 0, int HP = 0, 
        int maxSP = 0, int SP = 0, 
        int attack = 0, int defense = 0, 
        int agile = 0, int luck = 0)
    {
        this.maxAP = maxAP;
        this.AP = AP;
        this.maxHP = maxHP;
        this.HP = HP;
        this.maxSP = maxSP;
        this.SP = SP;
        this.attack = attack;
        this.defense = defense;
        this.agile = agile;
        this.luck = luck;
    }
    
    public static CharStat operator +(CharStat a, CharStat b)
    {
        return new CharStat
        {
            maxAP = a.maxAP + b.maxAP,
            AP = a.AP + b.AP,
            maxHP = a.maxHP + b.maxHP,
            HP = a.HP + b.HP,
            maxSP = a.maxSP + b.maxSP,
            SP = a.SP + b.SP,
            attack = a.attack + b.attack,
            defense = a.defense + b.defense,
            agile = a.agile + b.agile,
            luck = a.luck + b.luck
        };
    }
}