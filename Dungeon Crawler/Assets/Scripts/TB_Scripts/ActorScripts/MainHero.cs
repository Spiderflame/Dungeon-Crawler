using UnityEngine;

public class MainHero : BaseChar
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialize();
    }

    public void initialize()
    {
        charName = "Protag";
        mind = 4;
        body = 3;
        speed = 3;
        level = 9;
        baseHP = 100;
        currHP = baseHP;
        baseMP = 20;
        currMP = baseMP;
        expHave = 0;
        hpGrowth = 20;
        mpGrowth = 15;

        basicAttack = ActionDatabase.basicBash;

        actions.Add(ActionDatabase.hotBreath);
        actions.Add(ActionDatabase.coldTouch);
    }
}
