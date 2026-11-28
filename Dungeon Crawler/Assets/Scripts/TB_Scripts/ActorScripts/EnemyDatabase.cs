using UnityEngine;

public static class EnemyDatabase
{
    public static void Skeleton(BaseChar ch)
    {
        ch.charName = "Skeleton";
        ch.mind = 100;
        ch.body = 15;
        ch.speed = 3;
        ch.level = 3;
        ch.baseHP = 50;
        ch.currHP = ch.baseHP;
        ch.baseMP = 10;
        ch.currMP = ch.baseMP;
        ch.status = "wait";

        ch.actions.Add(ActionDatabase.basicBash);
        ch.actions.Add(ActionDatabase.hotBreath);
        ch.actions.Add(ActionDatabase.coldTouch);
    }
}
