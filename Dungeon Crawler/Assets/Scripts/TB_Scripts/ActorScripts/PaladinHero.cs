using UnityEngine;

public class PaladinHero : BaseChar
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialize();
    }

    public void initialize()
    {
        charName = "Paladin";
        mind = 2;
        body = 7;
        speed = 1;
        level = 9;
        baseHP = 100;
        currHP = baseHP;
        baseMP = 20;
        currMP = baseMP;
        expHave = 0;
        hpGrowth = 30;
        mpGrowth = 10;

        basicAttack = ActionDatabase.basicBash;

        actions.Add(ActionDatabase.coldTouch);
        actions.Add(ActionDatabase.groupHeal);
    }
}
