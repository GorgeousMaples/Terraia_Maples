using System.Collections.Generic;
using UnityEngine;

public class EnemyManger : Singleton<EnemyManger>
{
    /* 预制体 */
    // 僵尸预制体
    [SerializeField] private Zombie zombiePrefab;
    // 史莱姆预制体
    [SerializeField] private Slime slimePrefab;
    
    /* 对象池 */
    private Pool<Zombie> zombiePool;
    private Pool<Slime> slimePool;
    
    protected override void OnAwake()
    {
        zombiePool = new Pool<Zombie>(zombiePrefab, transform);
        slimePool = new Pool<Slime>(slimePrefab, transform);
    }

    // 生成怪物
    public void GenerateEnemy()
    {
        // 获取一个生成的坐标
        var (x, y) = GameManager.instance.GenerateEnemyPos();
        var pos = new Vector3(x, y + 1, 0);
        // 随机生成僵尸或史莱姆
        if (Random.Range(0, 2) == 1)
        {
            var zombie = zombiePool.Take(pos);
            zombie.Init();
        }
        else
        {
            var slime = slimePool.Take(pos);
            slime.Init();
        }
    }
    
    // 回收怪物
    public void ReturnEnemy(Enemy enemy)
    {
        if (enemy is null) return;
    
        // 使用模式匹配
        switch (enemy)
        {
            case Zombie zombie:
                zombiePool.Return(zombie);
                break;
            case Slime slime:
                slimePool.Return(slime);
                break;
            default:
                // 未知的类型则直接销毁
                Destroy(enemy.gameObject);
                break;
        }
    }
}