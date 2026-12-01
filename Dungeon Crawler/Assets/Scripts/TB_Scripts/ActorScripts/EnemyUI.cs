
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EnemyGroupUI : MonoBehaviour
{
    public GameObject mainImagePrefab;

    public Transform enemyIconsContainer;

    public GameObject enemyIconPrefab;

    public void Setup(BaseChar enemy, int spawnCount, BattleStateMachine BSM)
    {
        GameObject bigEnemy = Instantiate(mainImagePrefab, enemyIconsContainer);

        EnemyImageTarget target = bigEnemy.GetComponent<EnemyImageTarget>();

        target.enemy = enemy;

        target.combatManager = BSM;

        //TODO: Set Sprites of enemy
        //bigEnemy.GetComponent<Image>().sprite = enemy.mainImage;

        // Generate individual enemy icons
        for (int i = 0; i < spawnCount; i++)
        {
            GameObject iconEnemy = Instantiate(enemyIconPrefab, bigEnemy.transform);

        }
    }
}
