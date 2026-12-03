using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class EnemyGroupUI : MonoBehaviour
{
    public GameObject mainImagePrefab;

    public Transform enemyIconsContainer;

    public GameObject enemyIconPrefab;

    private List<GameObject> enemyImages = new List<GameObject>();

    public List<EnemyGroup> enemyGroups = new List<EnemyGroup>();

    public void Setup(BaseChar enemy, int spawnCount, BattleStateMachine BSM)
    {
        EnemyGroup group = new EnemyGroup();

        group.enemy = enemy;
        enemy.enemyGroupUI = this;

        group.mainImage = Instantiate(mainImagePrefab, enemyIconsContainer);

        EnemyImageTarget target = group.mainImage.GetComponent<EnemyImageTarget>();

        target.enemy = enemy;
        target.combatManager = BSM;

        //TODO: Set Sprites of enemy
        //bigEnemy.GetComponent<Image>().sprite = enemy.mainImage;

        // Generate individual enemy icons
        for (int i = 0; i < spawnCount; i++)
        {
            GameObject iconEnemy = Instantiate(enemyIconPrefab, group.mainImage.transform);

            group.enemyIcons.Add(iconEnemy);
        }

        //Sets multiple hp
        enemy.currHP *=  spawnCount;
        enemy.numOfEnemy = spawnCount;

        enemyGroups.Add(group);
    }

    public void ClearEnemyUI()
    {
        foreach (EnemyGroup group in enemyGroups)
        {
            Destroy(group.mainImage);
        }
        enemyGroups.Clear();
    }

    public void RemoveEnemyIcon(BaseChar enemy)
    {
        EnemyGroup group = enemyGroups.Find(g => g.enemy == enemy);

        if (group == null || group.enemyIcons.Count == 0)
            return;

        GameObject icon = group.enemyIcons[group.enemyIcons.Count - 1];

        Destroy(icon);

        group.enemyIcons.RemoveAt(group.enemyIcons.Count - 1);

        group.enemy.numOfEnemy--;

        if (group.enemy.numOfEnemy <= 0)
        {
            Destroy(group.mainImage);

            enemyGroups.Remove(group);
        }

        Debug.Log(enemy.charName + " remaining: " + enemy.numOfEnemy);
    }

    public void destroyMainIcon(BaseChar enemy)
    {
        EnemyGroup group = enemyGroups.Find(g => g.enemy == enemy);

        if (group.mainImage != null)
        {
            Destroy(group.mainImage);

            enemyGroups.Remove(group);            
        }
        
    }
}

public class EnemyGroup
{
    public BaseChar enemy;

    public GameObject mainImage;

    public List<GameObject> enemyIcons = new List<GameObject>();
}
