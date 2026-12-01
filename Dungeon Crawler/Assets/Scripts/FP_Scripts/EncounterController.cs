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
        int rand = Random.Range(0,10);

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
        GameObject EP = Instantiate(enemyPrefab, enemyParent.transform);
        BaseChar chara = EP.GetComponent<BaseChar>();
        EnemyDatabase.Skeleton(chara);
        BSM.enemyList.Add(chara);
        enemyDisplay.Setup(chara, 3, BSM);

        GameObject EP2 = Instantiate(enemyPrefab, enemyParent.transform);
        BaseChar chara2 = EP2.GetComponent<BaseChar>();
        EnemyDatabase.Goblin(chara2);
        BSM.enemyList.Add(chara2);
        enemyDisplay.Setup(chara2, 2, BSM);
        #endregion

        BSM.battleBegin();
    }
}
