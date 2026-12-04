using UnityEngine;
using UnityEngine.UI;
using TMPro;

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
        charaInfo.text += $"Next Lv: 500\n";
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
        chara.mind++;
        DisplayCharacter(chara);
    }

    public void addBody()
    {
        chara.body++;
        DisplayCharacter(chara);
    }

    public void addSpeed()
    {
        chara.speed++;
        DisplayCharacter(chara);
    }
}
