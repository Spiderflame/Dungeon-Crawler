using UnityEngine;

public static class EnemyDatabase
{
    public static void Skeleton(BaseChar ch)
    {
        ch.charName = "Skeleton";
        ch.mind = 5;
        ch.body = 10;
        ch.speed = 3;
        ch.level = 5;
        ch.baseHP = 25;
        ch.currHP = ch.baseHP;
        ch.baseMP = 10;
        ch.currMP = ch.baseMP;
        ch.status = "wait";
        ch.isHero = false;
        ch.expGive = 100;

        ch.actions.Add(ActionDatabase.basicBash);
        ch.actions.Add(ActionDatabase.hotBreath);
        ch.actions.Add(ActionDatabase.coldTouch);
    }

    public static void Goblin(BaseChar ch)
    {
        ch.charName = "Goblin";
        ch.mind = 8;
        ch.body = 7;
        ch.speed = 5;
        ch.level = 5;
        ch.baseHP = 30;
        ch.currHP = ch.baseHP;
        ch.baseMP = 10;
        ch.currMP = ch.baseMP;
        ch.status = "wait";
        ch.isHero = false;
        ch.expGive = 125;

        ch.actions.Add(ActionDatabase.basicSlash);
        ch.actions.Add(ActionDatabase.hotBreath);
        ch.actions.Add(ActionDatabase.coldTouch);
    }

    public static void Minotaur(BaseChar ch)
    {
        ch.charName = "Minotaur";
        ch.mind = 15;
        ch.body = 35;
        ch.speed = 5;
        ch.level = 20;
        ch.baseHP = 200;
        ch.currHP = ch.baseHP;
        ch.baseMP = 50;
        ch.currMP = ch.baseMP;
        ch.status = "wait";
        ch.isHero = false;

        ch.actions.Add(ActionDatabase.basicBash);
    }
}
