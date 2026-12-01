using UnityEngine;
using UnityEngine.UI;

public class EnemyImageTarget : MonoBehaviour
{
    public BaseChar enemy;

    public BattleStateMachine combatManager;

    public void SelectEnemy()
    {
        combatManager.HSM.selectTarget(enemy);
    }
}