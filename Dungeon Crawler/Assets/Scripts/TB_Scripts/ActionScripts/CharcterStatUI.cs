using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class CharcterStatUI : MonoBehaviour
{
    [Header("Character Info")]
    public Image characterImage;
    public TMP_Text charaInfo;
    public TMP_Text characterStats;
    public BaseChar chara;


    public void DisplayCharacter(BaseChar character)
    {
        if (character == null){ return; }
        chara = character;

        charaInfo.text = $"Name: {character.charName}\n";
        charaInfo.text += $"Level: {character.level}\n";
        charaInfo.text += $"Next Lv: {character.expHave}\n";
        charaInfo.text += $"{character.currHP} / {character.baseHP}\n";
        charaInfo.text += $"{character.currMP} / {character.baseMP}";

        // Stats
        characterStats.text = $"Mind: {character.mind.ToString()}\n";
        characterStats.text += $"Body: {character.body.ToString()}\n";
        characterStats.text += $"Speed: {character.speed.ToString()}";

        //TODO: If you can level up show leveling panel
    }

    public void addMind()
    {
        if (chara.expHave >= 500)
        {
            chara.levelUp();
            chara.mind++;
        }
        else
        {
            Debug.Log("Not enough EXP");
        }

        DisplayCharacter(chara);
    }

    public void addBody()
    {
        if (chara.expHave >= 500)
        {
            chara.levelUp();
            chara.body++;
        }
        else
        {
            Debug.Log("Not enough EXP");
        }
        
        DisplayCharacter(chara);
    }

    public void addSpeed()
    {
        if (chara.expHave >= 500)
        {
            chara.levelUp();
            chara.speed++;
        }
        else
        {
            Debug.Log("Not enough EXP");
        }

        DisplayCharacter(chara);
    }
}
