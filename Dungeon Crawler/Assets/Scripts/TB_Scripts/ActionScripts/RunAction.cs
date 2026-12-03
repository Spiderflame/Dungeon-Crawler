using UnityEngine;

public class RunAction : BaseAction
{
    public RunAction(string actionName, string desc) :base(actionName, desc)
    {
        //Don't really need more since this is a one off
    }

    public override void Execute(BaseChar user, BaseChar target)
    {
        base.Execute(user, target);

        BattleStateMachine bsm = UnityEngine.Object.FindFirstObjectByType<BattleStateMachine>();

        //Chance to flee needs to be between
        //(1, 50*(U.Speed/T.Speed))
        //out of 100 to actually escape
        int rand = Random.Range(1, 100);

        float avgEnemySpeed = 1f;
        foreach(BaseChar E in bsm.enemyList)
        {
            avgEnemySpeed += (float)E.speed;
        }
        avgEnemySpeed /= bsm.enemyList.Count;
        
        float runChance = 80f * ((float)user.speed/avgEnemySpeed);
        
        if (rand >= 1 && rand <= runChance)
        {
            bsm.ranAway = true;
            bsm.exitCombat();
            Debug.Log("Ran from combat");
        }
    }
}
