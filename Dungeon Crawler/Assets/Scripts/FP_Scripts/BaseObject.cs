using UnityEngine;

[System.Serializable]
public class BaseObject : MonoBehaviour
{
    public bool wall = false;
    public bool canHeal = false;

    public void HealParty(BaseChar[] party)
    {
        if (!canHeal) return;

        foreach (BaseChar character in party)
        {
            if (character != null)
            {
                character.currHP = character.baseHP;
                character.currMP = character.baseMP;
                character.isDead = false;
            }
        }

        Debug.Log("Party fully healed!");
    }
}
