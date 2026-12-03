using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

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

            button.GetComponentInChildren<TextMeshProUGUI>().text = spl.actionName;
        }
        
    }

    public void selectSpell(BaseAction spell)
    {
        onSpellSelected?.Invoke(spell);
        CloseMagicMenu();
        bsm.HSM.startTargeting(spell, "MAGIC");
    }

    public void CloseMagicMenu()
    {
        magicPanel.SetActive(false);
    }
}
