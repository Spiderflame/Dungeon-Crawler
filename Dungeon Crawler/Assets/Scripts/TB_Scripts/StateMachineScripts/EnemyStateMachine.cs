using JetBrains.Annotations;
using UnityEngine;
using System.Collections;

public class EnemyStateMachine : MonoBehaviour
{
    public BaseChar target;
    public BattleStateMachine BSM;
    public BaseChar enemy;
    public int enemyIndex;
    public int enemyNum; //Makes turns keep going for number of enemies

    public enum EnemyPhase
    {
        START,
        PLANNING,
        DONE,
        EXECUTE,
        END
    }

    public EnemyPhase currentPhase;

    void Start()
    {
        enemyIndex = 0;
        currentPhase = EnemyPhase.START;
        enemyNum = 0;
    }

    void Update()
    {
        if(BSM.battleState == BattleStateMachine.BattleStates.ENEMY){
            switch (currentPhase)
            {
                case(EnemyPhase.START):
                    enemyIndex = 0;
                    enemyNum = 1;
                    enemy = BSM.enemyList[enemyIndex];
                    currentPhase = EnemyPhase.EXECUTE;
                break;
                case(EnemyPhase.EXECUTE):
                    Debug.Log("Enemy Execute Phase...");
                    if (enemyIndex >= BSM.enemyList.Count)
                    {
                        currentPhase = EnemyPhase.PLANNING;
                        Debug.Log("Out of list");
                        Debug.Log(enemyIndex);
                        enemyNum = 1;
                        StartCoroutine(executeEnemyTurn());
                    }
                    else
                    {
                        enemy = BSM.enemyList[enemyIndex];
                        if (enemy.isDead)
                        {
                            Debug.Log(enemy.charName + " is dead");
                            enemyIndex++;
                            enemyNum = 1;
                        }
                        else
                        {
                            Debug.Log(enemy.charName + "'s turn!");
                            Debug.Log("QUEUING: " + enemy.charName + " #" + enemyNum);
                            ChooseAction();
                            if (enemyNum < enemy.numOfEnemy)
                            {
                                enemyNum++;
                            }
                            else
                            {
                                enemyIndex++;
                                enemyNum = 1;
                            }
                        }
                        //TODO: Prevent if all players are dead
                        //TODO: Seperate action and target
                    }
                break;
                case(EnemyPhase.PLANNING):
                    
                break;
                case(EnemyPhase.END):
                    BSM.battleState = BattleStateMachine.BattleStates.HERO;
                    Debug.Log(currentPhase);
                    currentPhase = EnemyPhase.START;
                break;
            }
            
        }
    }

    void ChooseAction()
    {
        target = BSM.heroList[Random.Range(0, BSM.heroList.Count)]; 
        //Need to distinguish between buffs and attacks
        while (target.isDead)
        {
            target = BSM.heroList[Random.Range(0, BSM.heroList.Count)];
            //need to stop/ never run this if all enemies are dead
        }
        
        int num;
        num = Random.Range(0, enemy.actions.Count);

        BaseAction currAction = enemy.actions[num];
        //Debug.Log(enemy.charName + " has choosen " + currAction.actionName + " on " + target.charName);
        
        BSM.queuedActionList.Add(new QueuedAction(enemy, currAction, target));
        Debug.Log("QUEUE SIZE: " + BSM.queuedActionList.Count);
        
        //currAction.Execute(enemy, target);
        //Debug.Log("Choosing action...");
        BSM.updateNameplate();
    }

    IEnumerator executeEnemyTurn()
    {

        yield return BSM.StartCoroutine(BSM.ExecuteActions());

        BSM.updateNameplate();

        currentPhase = EnemyPhase.END;
    }
}
