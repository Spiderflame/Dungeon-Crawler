using UnityEngine;

public class EncounterController : MonoBehaviour
{
    int stepChance = 0;
    public BattleStateMachine BSM;
    public GameObject enemyPrefab;
    public GameObject enemyParent;
    public EnemyGroupUI enemyDisplay;

    public int randomEncounter(int n)
    {
        int rand = Random.Range(0,15);

        if (n > 10)
        {
            if(stepChance >= rand)
            {
                //TODO: Encounter function
                Encounter();
                stepChance = 0;
                return 0;
            }
            else
            {
                stepChance++;
            }
        }

        return n;
    }

    public void Encounter()
    {
        BSM.combatCanvas.SetActive(true);
        BSM.combatObjects.SetActive(true);
        
        #region Enemy Spawning
        //Randomly spawns and amount of skeletons and goblins
        int r = Random.Range(1,5);
        GameObject EP = Instantiate(enemyPrefab, enemyParent.transform);
        BaseChar chara = EP.GetComponent<BaseChar>();
        EnemyDatabase.Skeleton(chara);
        BSM.enemyList.Add(chara);
        enemyDisplay.Setup(chara, r, BSM);

        r = Random.Range(1,4);
        GameObject EP2 = Instantiate(enemyPrefab, enemyParent.transform);
        BaseChar chara2 = EP2.GetComponent<BaseChar>();
        EnemyDatabase.Goblin(chara2);
        BSM.enemyList.Add(chara2);
        enemyDisplay.Setup(chara2, r, BSM);
        #endregion

        BSM.battleBegin();
    }
}
