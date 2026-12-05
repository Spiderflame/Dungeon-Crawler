using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using TMPro;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;

public class BattleStateMachine : MonoBehaviour
{
    public enum BattleStates
    {
        HERO,
        ENEMY,
        WIN,
        LOSE
    }
    
    public BattleStates battleState;

    //Lists of Heros and Enemies
    public List<BaseChar> heroList = new List<BaseChar>();
    public List<BaseChar> enemyList = new List<BaseChar>();

    public List<QueuedAction> queuedActionList = new List<QueuedAction>();

    //
    public GameObject nameplatePrefab;
    public Transform nameplateParent;
    public List<PlayerNameplate> playerNameplates = new List<PlayerNameplate>();

    public GameObject dialougeBox;
    public GameObject dialougeBoxBG;

    public TMP_Text battleText;
    public GameObject combatCanvas;
    public GameObject combatObjects;
    public GameObject player;

    public HeroStateMachine HSM;
    public EnemyGroupUI EGUI;
    public MagicMenu magicMenu;
    public bool ranAway = false;
    public int xpGained;

    public void battleBegin()
    {
        player.GetComponent<PlayerInput>().canMove = false;
        ranAway = false;
        foreach(BaseChar e in enemyList)
        {
            xpGained += e.expGive * e.numOfEnemy; //Xp gained for defeating all enemies in battle
        }
        
        battleState = BattleStates.HERO;

        GameObject[] heroes = GameObject.FindGameObjectsWithTag("Hero");

        foreach (GameObject h in heroes)
        {
            heroList.Add(h.GetComponent<BaseChar>());
        }

        //TODO: add enemy images here

        HSM.HSM_Start();
    }

    public void handle_states(BattleStates new_state)
    {
        battleState = new_state;
        
        switch (battleState)
        {
            case(BattleStates.HERO):
                //Hero turn
            break;
            case(BattleStates.ENEMY):
                //Enemy turn
                Debug.Log("Enemy Turn");
            break;
            case(BattleStates.WIN):
                //Win Screen
                Debug.Log("VICTORY");
                foreach(BaseChar h in heroList)
                {
                    h.gainExp(xpGained);
                }
                exitCombat();
            break;
            case(BattleStates.LOSE):
                //Game Over
                Debug.Log("GAMER OVER");
                exitCombat();
            break;
        }
    }

    public string getHeroNamePlate(int x)
    {
        //<mspace=18px>1-CARSON*********-*99/*99-***-STATUS</mspace>
        string NAME = heroList[x].charName.PadRight(15).ToString();
        string C_HP = heroList[x].currHP.ToString().PadLeft(3);
        string M_HP = heroList[x].baseHP.ToString().PadLeft(3);
        string C_MP = heroList[x].currMP.ToString().PadLeft(2);
        string St = heroList[x].status.ToString().PadLeft(6);
        string result = $"<mspace=50px>{x + 1} {NAME} {C_HP}/{M_HP} {C_MP} {St}</mspace>";
        //text.text = $"<mspace=18px>{result}</mspace>";
        return result;
    }

    public void updateNameplate()
    {
        for (int i = 0; i < heroList.Count; i++)
        {
            playerNameplates[i].nameplate.text = getHeroNamePlate(i);
        }
    }

    public void winOrLose()
    {
        int dead = 0;
        
        foreach(BaseChar H in heroList)
        {
            if (H.isDead)
            {
                dead++;
            }
        }
        if(dead >= heroList.Count)
        {
            //If all players are dead
            StopAllCoroutines();
            handle_states(BattleStates.LOSE);
            return;
        }
        
        dead = 0;

         foreach(BaseChar E in enemyList)
        {
            if (E.isDead)
            {
                dead++;
            }
        }
        if(dead >= enemyList.Count)
        {
            //If all players are dead
            StopAllCoroutines();
            handle_states(BattleStates.WIN);
            return;
        }
    }

    public IEnumerator ExecuteActions()
    {
        queuedActionList.Sort((a, b) => a.user.speed.CompareTo(b.user.speed));
        queuedActionList.Reverse();
        
        while (queuedActionList.Count > 0)
        {
            var CA = queuedActionList[0];
            
            Debug.Log(CA.user.charName + " has choosen " + CA.action + " on " + CA.target);
            Debug.Log(CA.user.charName + "'s speed: " + CA.user.speed);
            
            Debug.Log("CA is null: " + (CA == null));
            Debug.Log("CA.user is null: " + (CA?.user == null));
            Debug.Log("CA.action is null: " + (CA?.action == null));
            Debug.Log("CA.target is null: " + (CA?.target == null));

            string[] m;
            if(CA.user == CA.target){
                m = new string[] {CA.user.charName + CA.action.desc};
            }
            else
            {
                m = new string[] {CA.user.charName + CA.action.desc + CA.target.charName};
            }

            dialougeBox.GetComponent<DialougeScript>().DisplayMessage(m);

            yield return new WaitUntil(() => dialougeBox.GetComponent<DialougeScript>().getTextDone());

            Debug.Log("EXECUTING: " + CA.user.charName);
            CA.action.Execute(CA.user, CA.target);

            if (!string.IsNullOrEmpty(CA.action.actionResult))
            {
                string[] resultMessage = { CA.action.actionResult };

                dialougeBox.GetComponent<DialougeScript>().DisplayMessage(resultMessage);

                yield return new WaitUntil(() => dialougeBox.GetComponent<DialougeScript>().getTextDone());
            }
            
            queuedActionList.Remove(CA);

            Debug.Log("Checking win or lose...");
            if (!ranAway)
            {
                winOrLose();
            }
            else
            {
                StopAllCoroutines();
                handle_states(BattleStates.WIN);
            }
            if((battleState != BattleStates.HERO) && (battleState != BattleStates.ENEMY))
            {
                break;
            }
        }

        Debug.Log("Actions Completed");
    }

    public void exitCombat()
    {   
        //Destroy player text panels
        foreach(PlayerNameplate PN in playerNameplates)
        {
            Destroy(PN.nameplate.gameObject);
        }
        playerNameplates.Clear();

        heroList.Clear();

        //Hide Combat Canvas
        combatCanvas.SetActive(false);

        //Destroy Enemey (Save Exp before this or give from here)
        //TODO: Clean up enemy icons
        EGUI.ClearEnemyUI();

        foreach (BaseChar E in enemyList)
        {
            Destroy(E.gameObject);
        }
        enemyList.Clear();

        //Hide Combat Objects
        combatObjects.SetActive(false);

        //Delete Qued actions
        queuedActionList.Clear();

        //Abillity to move again
        player.GetComponent<PlayerInput>().canMove = true;

        Debug.Log("Exited combat");
    }
}
