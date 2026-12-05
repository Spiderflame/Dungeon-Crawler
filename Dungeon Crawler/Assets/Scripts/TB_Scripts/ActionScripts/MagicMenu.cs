using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Unity.VisualScripting;

public class MagicMenu : MonoBehaviour
{
    public GameObject magicPanel;
    public Transform spellContainer;
    public GameObject spellButtonPrefab;
    public System.Action<BaseAction> onSpellSelected;
    public BattleStateMachine bsm;

    public void OpenMagicMenu(List<BaseAction> spells)
    {
        magicPanel.SetActive(true);

        foreach (Transform child in spellContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (BaseAction spl in spells)
        {
            GameObject button = Instantiate(spellButtonPrefab, spellContainer);

            button.GetComponent<Button>().onClick.AddListener(() => { selectSpell(spl); });

            button.GetComponentInChildren<TextMeshProUGUI>().text = spl.actionName + " " + spl.cost + "mp";
        }
        
    }

    public void selectSpell(BaseAction spell)
    {
        BaseChar caster = bsm.HSM.hero;

        if (caster.currMP < spell.cost)
        {
            Debug.Log("Low MP");
            magicPanel.SetActive(false);
            bsm.HSM.ABPanel.SetActive(true);
            return;
        }

        onSpellSelected?.Invoke(spell);
        CloseMagicMenu();

        if (spell is BaseHeal heal && heal.partyWide)
        {
            bsm.HSM.selectAllTargets(spell, "MAGIC", bsm.heroList);
        }
        else
        {
            bsm.HSM.startTargeting(spell, "MAGIC");
        }
    }

    public void CloseMagicMenu()
    {
        magicPanel.SetActive(false);
    }
}
