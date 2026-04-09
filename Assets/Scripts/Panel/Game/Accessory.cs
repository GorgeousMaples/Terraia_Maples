using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Accessory", menuName = "Terraria/Accessory")]
public class Accessory : InventoryItem
{
    public AccessoryEffect effect;
}
