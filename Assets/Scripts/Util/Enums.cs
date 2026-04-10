// 面板枚举
public enum PanelType
{
    Start, Game, Inventory, Pause, Death
}

// 功能类型
public enum FuncType
{
    剑, 镐, 斧, 方块, 药水, 食物
}

// 道具类型（类型枚举只能依次往后面加，不能往中间加）
public enum ItemType
{
    铁剑, 铁镐, 铁斧, 泥土, 石头, 铁矿, 铁锭, 木材, 史莱姆凝胶,
    工作台, 熔炉, 铁砧, 火把, 敏捷药水, 铁皮药水, 荆棘药水, 治疗药水, 恢复药水,
    幸运马掌, 猛爪手套
}

// 合成类型
public enum CraftType
{
    徒手, 工作台, 熔炉, 铁砧
}

// 对象类型（生物对象）
public enum RoleType
{
    玩家, 怪物
}

// buff 类型
public enum BuffType
{
    敏捷, 铁皮, 耐药性, 荆棘, 恢复
}