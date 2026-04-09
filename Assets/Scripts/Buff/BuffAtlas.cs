using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffAtlas", menuName = "Terraria/BuffAtlas")]
public class BuffAtlas : ScriptableObject
{
    public List<Buff> buffs;
}
