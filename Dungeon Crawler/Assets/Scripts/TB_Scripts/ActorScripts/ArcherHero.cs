using UnityEngine;

public class ArcherHero : BaseChar
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialize();
    }

    public void initialize()
    {
        charName = "Archer";
        mind = 3;
        body = 1;
        speed = 6;
        level = 9;
        baseHP = 100;
        currHP = baseHP;
        baseMP = 20;
        currMP = baseMP;
        expHave = 0;
        hpGrowth = 10;
        mpGrowth = 20;

        basicAttack = ActionDatabase.basicBash;

        actions.Add(ActionDatabase.hotBreath);
        actions.Add(ActionDatabase.coldTouch);
    }
}
