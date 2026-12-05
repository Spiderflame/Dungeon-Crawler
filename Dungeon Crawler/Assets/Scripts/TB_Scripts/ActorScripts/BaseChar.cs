using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

[System.Serializable]
public class BaseChar : MonoBehaviour
{
    public string charName;

    //TODO: add images for charcter/enemy art
    public Sprite mainImage;
    
    #region Stats
    //Total and current HP/MP
    public float baseHP;
    public float currHP;
    public float baseMP;
    public float currMP;

    //Charcter stats
    public float mind; //related to magic, healing, and crit chance
    public float body; //related to physical attacks and taking hits
    public float speed; //related to accuracy, evasion, turn order, and escape chance

    public float level;
    #endregion

    public string status = "";//only used for Heros
    public int numOfEnemy = 1; //Used for enemy counts
    public bool isDead = false;
    public bool isBlocking = false; //halves damage if is blocking

    #region Buff Stages
    // Buff stages
    public int attackBuffStage = 0;
    public int defenseBuffStage = 0;
    public int speedBuffStage = 0; //buffs accuracy, evasion, turn order, and escape chance
    #endregion

    //key ex: BaseAttack.DamageType.FIRE
    //Able to change an enemies damage resistances
    public Dictionary<BaseAttack.DamageType, float> resistances = new Dictionary<BaseAttack.DamageType, float>(){
        { BaseAttack.DamageType.BASH, 1f},
        { BaseAttack.DamageType.SLASH, 1f},
        { BaseAttack.DamageType.PIERCE, 1f},
        { BaseAttack.DamageType.FIRE, 1f},
        { BaseAttack.DamageType.ICE, 1f}
    };

    public List<BaseAction> actions = new List<BaseAction>();

    public BaseAttack basicAttack = ActionDatabase.basicBash; //only used for Heros
    public DefendAction baseDefend = ActionDatabase.defend;
    public RunAction baseRun = ActionDatabase.runAway;

    public EnemyGroupUI enemyGroupUI;
    public bool isHero;

    public int expGive;
    public int expHave; //For player amount of exp

    public float hpGrowth;
    public float mpGrowth;

    public void gainExp(int xp)
    {
        expHave += xp;
    }

    public void levelUp()
    {
        expHave -= 500;
        
        baseHP += hpGrowth;
        currHP += hpGrowth;
        baseMP += mpGrowth;
        currMP += mpGrowth;

        level++;
    }

    public void takeDamage(float damageAmount)
    {
        if (!isBlocking)
        {
            currHP -= damageAmount;
        }
        else
        {
            currHP -= Mathf.Ceil(damageAmount/2f);
        }

        if (currHP <= 0)
        {
            isDead = true;
            status = "DEAD";
            currHP = 0;
            numOfEnemy = 0;

            if ((enemyGroupUI != null) && !isHero)
            {
                enemyGroupUI.destroyMainIcon(this);
            }

        }

        if (numOfEnemy > 0)
        {
            int remainingEnemies = Mathf.CeilToInt(currHP / baseHP);

            while (numOfEnemy > remainingEnemies)
            {
                if ((enemyGroupUI != null) && !isHero)
                {
                    enemyGroupUI.RemoveEnemyIcon(this);
                }

            }
        }
    }

    public bool spendMP(float c)
    {
        if (currMP < c)
        {
            Debug.Log("Not enough MP!");
            return false;
        }

        currMP -= c;
        return true;
    }

    public void heal(float healAmount)
    {
        currHP += healAmount;

        if(currHP > baseHP)
        {
            currHP = baseHP;
        }
    }

    public float getResistance(BaseAttack.DamageType element)
    {
        if (resistances.ContainsKey(element))
        {
            return resistances[element];
        }
        
        return 1f;
    }

    public float getBuffMultipler(int stage)
    {
        if(stage > 0f)
        {
            return (stage + 2f) / 2f;
        }
        else if(stage < 0f)
        {
            return 2f / (Mathf.Abs(stage) + 2f);
        }
        else
        {
            return 1f;
        }
        
    }


}
