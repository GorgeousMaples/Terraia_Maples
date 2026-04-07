using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CraftRule", menuName = "Terraria/CraftRule")]
public class CraftRule : ScriptableObject
{
    public InventoryItem targetItem;
    public List<Material> materials = new();
    // 是否需要工作台
    public CraftType craftType;

    [Serializable]
    public class Material
    {
        public InventoryItem item;
        public int count;
    }
}
