using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BuffBar : MonoBehaviour
{
    // 格子预制体
    [SerializeField] private BuffBlock buffBlockPrefab;
    // buff 集
    [SerializeField] private BuffAtlas buffAtlas;
    // buff 字典
    private Dictionary<BuffType, BuffBlock> blockDict = new();

    private void Awake()
    {
        // 初始化格子
        foreach (var buff in buffAtlas.buffs)
        {
            var block = Instantiate(buffBlockPrefab, transform);
            block.gameObject.SetActive(false);
            block.Init(buff);
            blockDict.Add(buff.type, block);
        }
    }
    
    // 启用药效
    public void ApplyBuff(BuffType type, int duration) => blockDict[type].Apply(duration);
    
    // 移除药效
    public void RemoveBuff(BuffType type) => blockDict[type].Remove();
}
