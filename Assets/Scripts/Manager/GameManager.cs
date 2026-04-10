using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class GameManager : Singleton<GameManager>
{
    /* 基础世界生成 */
    // 种子
    [field: SerializeField] public int seed { get; private set; } = 20;

    // 区块大小
    [field: SerializeField] public Vector2Int chunkSize { get; private set; } = new(40, 30);

    // 区块缩放
    [field: SerializeField] public int chunkScale { get; private set; } = 16;

    // 世界大小
    public Vector2Int worldSize { get; private set; }

    // 高度最小值
    [field: SerializeField] public float heightMin { get; private set; } = 60;

    // 高度最大值
    [field: SerializeField] public float heightMax { get; private set; } = 50;

    // 高度缩放
    [field: SerializeField, Range(0, 0.1f)]
    public float heightScale { get; private set; } = 0.01f;

    /* 洞穴生成 */
    // 洞穴阈值
    [field: SerializeField, Range(0, 1)] public float caveThreshold { get; private set; } = 0.5f;

    // 洞穴缩放
    [field: SerializeField, Range(0, 0.1f)]
    public float caveScale { get; private set; } = 0.01f;

    // 某处是否是洞穴
    public bool[,] cavePoints { get; private set; }

    // 矿物生成
    [field: SerializeField] public OreClass[] ores { get; private set; }

    /* 植物生成 */
    // 树木阈值
    [field: SerializeField, Range(0, 1)] public float treeThreshold { get; private set; }

    // 树木频率
    [field: SerializeField, Range(0, 1)] public float treeFrequency { get; private set; }

    // 植被阈值
    [field: SerializeField, Range(0, 1)] public float plantThreshold { get; private set; }

    // 植被频率
    [field: SerializeField, Range(0, 1)] public float plantFrequency { get; private set; }

    /*  世界生成 */
    public TileClass[,,] tileData;
    public Tilemap[] tilemaps;
    public TileAtlas tileAtlas;
    [HideInInspector] public bool isInit = false;

    /* 玩家生成 */
    // 玩家预制体
    [SerializeField] private Player playerPrefab;

    [SerializeField] private Zombie zombiePrefab;

    // 玩家实体
    public Player player { get; private set; }

    // 玩家输入
    private PlayerInput input;

    // 动作键盘映射
    public PlayerInput.GamePlayActions actions => input.GamePlay;

    /* 挖掘相关 */
    // 正在挖掘
    private bool isDigging = false;

    // 正在饮用
    private bool isDrinking = false;

    // 最大挖掘距离
    private float maxDigDistance = 5f;

    // 挖掘计时器
    public Clock digClock = new(1);

    // 被锁定的坐标
    private Vector3Int lockedPos;

    // 树字典
    private List<(int, int)>[,] treeDict;

    /* 物品相关 */
    // 当前选择的物品
    private InventoryItem selectedItem => UIManager.instance.gamePanel.inventoryBar.selectedItem;

    // 方位
    private (int, int)[] dirs = { (-1, 0), (1, 0), (0, -1), (0, 1) };

    // 掉落物管理器
    private DropItemManager dropItemManager => DropItemManager.instance;

    /* 怪物相关 */
    private Pool<Enemy> enemyPool;

    protected override void OnAwake()
    {
        worldSize = chunkSize * chunkScale;
        cavePoints = new bool[worldSize.x, worldSize.y];
        tileData = new TileClass[4, worldSize.x, worldSize.y];
        treeDict = new List<(int, int)>[worldSize.x, worldSize.y];
        enemyPool = new Pool<Enemy>(zombiePrefab, transform);
        input = new PlayerInput();
        input.Enable();
    }

    private void Start()
    {

    }

    private void Update()
    {
        if (!isInit) return;
        PlaceBlock();
        DigBlock();
        DrinkPotion();
    }

    // 初始化世界
    public void InitWorld(int seed)
    {
        if (seed == 0)
            seed = Random.Range(-1000, 1000); // 如果种子为 0， 则随机生成一个种子
        Random.InitState(seed); // 根据种子设定随机器
        InitCaves(); // 初始化洞穴
        InitMap(); // 初始化地图
        InitPlayer(); // 初始化玩家
    }

    // 初始化玩家
    private void InitPlayer()
    {
        var x = worldSize.x / 2;
        var y = GetHeight(x) + 1;
        player = Instantiate(playerPrefab, new Vector3(x, y, 0), Quaternion.identity);
    }

    // 玩家重生
    public void Reborn()
    {
        var x = worldSize.x / 2;
        var y = GetHeight(x) + 1;
        player.health = player.maxHealth / 2; // 恢复一半的血量
        player.transform.position = new Vector3(x, y, 0);
    }

    // 放置瓦片
    private void PlaceTile(TileClass tileClass, int x, int y)
    {
        if (x < 0 || x >= worldSize.x || y < 0 || y >= worldSize.y) return;
        var layer = tileClass.GetLayer();
        // 在对应图层的指定位置放入指定瓦片
        tilemaps[layer].SetTile(new Vector3Int(x, y, 0), tileClass.tile);
        tileData[layer, x, y] = tileClass;
    }

    // 破坏瓦片
    private TileClass RemoveTile(int layer, int x, int y)
    {
        if (tileData[layer, x, y] == null) return null;
        tilemaps[layer].SetTile(new Vector3Int(x, y, 0), null);
        var item = tileData[layer, x, y];
        tileData[layer, x, y] = null;
        return item;
    }

    // 初始化地图
    private void InitMap()
    {
        // 生成地形
        for (var x = 0; x < worldSize.x; x++)
        {
            var height = GetHeight(x);
            for (var y = 0; y < height; y++)
            {
                TileClass tileToPlace;
                if (y > height - Random.Range(3, 5))
                    tileToPlace = tileAtlas.surfaceBlock1;
                else if (y > height - Random.Range(30, 40))
                    tileToPlace = tileAtlas.surfaceBlock2;
                else
                    tileToPlace = tileAtlas.stoneBlock;

                // 生成矿物
                foreach (var ore in ores)
                {
                    var p = Mathf.PerlinNoise((x + ore.offset) * ore.frequence, (y + ore.offset) * ore.frequence);
                    if (p < ore.radius)
                    {
                        tileToPlace = ore;
                        break;
                    }
                }

                // 如果不是洞穴，则放置方块
                if (!cavePoints[x, y] || y <= 2) PlaceTile(tileToPlace, x, y);

                // 生成墙壁
                if (y != height - 1)
                {
                    if (y > height - Random.Range(30, 40))
                        PlaceTile(tileAtlas.surfaceWall, x, y); // 生成表层墙
                    else
                        PlaceTile(tileAtlas.stoneWall, x, y); // 生成深层墙
                }
            }
        }

        // 生成植物
        for (var x = 0; x < worldSize.x; x++)
        {
            var height = GetHeight(x);
            const int ground = (int)Layers.Ground;
            const int addons = (int)Layers.Addons;
            for (var y = 0; y < height; y++)
            {
                if (y == height - 1 && tileData[ground, x, y] == tileAtlas.surfaceBlock1)
                {
                    // 生成植被
                    var p = Mathf.PerlinNoise((x + seed) * plantFrequency, (y + seed) * plantFrequency);
                    if (p > plantThreshold)
                    {
                        PlaceTile(tileAtlas.plant, x, y + 1);
                        break;
                    }

                    // 生成树
                    p = Mathf.PerlinNoise((x + seed) * treeFrequency, (y + seed) * treeFrequency);
                    if (p > treeThreshold)
                    {
                        // 树和树之间不能贴着生长
                        if (x > 0 && tileData[addons, x - 1, GetHeight(x - 1)] != tileAtlas.tree && x < worldSize.x - 1
                            && tileData[addons, x + 1, GetHeight(x + 1)] != tileAtlas.tree)
                        {
                            SpawnTree(x, y + 1);
                        }
                    }
                }
            }
        }
    }

    // 初始化洞穴
    private void InitCaves()
    {
        for (var x = 0; x < worldSize.x; x++)
        {
            var height = GetHeight(x);
            for (var y = 0; y < height; y++)
            {
                var p = (float)y / height;
                var v = Mathf.PerlinNoise((x + seed) * caveScale, (y + seed) * caveScale);
                v /= 0.5f + p; // 高度越低，越有可能生成洞穴
                cavePoints[x, y] = v > caveThreshold;
            }
        }
    }

    // 放置树瓦片
    private void PlaceTreeTile(int x, int y, List<(int, int)> list)
    {
        PlaceTile(tileAtlas.tree, x, y);
        list.Add((x, y));
        treeDict[x, y] = list;
    }

    // 生成树
    private void SpawnTree(int x, int y)
    {
        if (x < 0 || x >= worldSize.x || y < 0 || y >= worldSize.y) return;
        var h = Random.Range(8, 15); // 树的高度
        var maxBranches = Random.Range(3, 10); // 最大树枝数
        var branchCount = 0; // 树枝计数
        const int ground = (int)Layers.Ground;
        const int addons = (int)Layers.Addons;
        // 树列表
        List<(int, int)> list = new();

        for (var ny = y; ny < y + h; ny++)
        {
            PlaceTreeTile(x, ny, list);
            // 判断能否生成树根
            if (ny == y)
            {
                if (Random.Range(0, 100) < 30)
                {
                    if (x > 0 && tileData[ground, x - 1, ny - 1] != null && tileData[ground, x - 1, ny] == null)
                        PlaceTreeTile(x - 1, ny, list);
                }

                if (Random.Range(0, 100) < 30)
                {
                    if (x < worldSize.x && tileData[ground, x + 1, ny - 1] != null &&
                        tileData[ground, x + 1, ny] == null)
                        PlaceTreeTile(x + 1, ny, list);
                }
            }
            // 判断能否生成树枝
            else if (ny >= y + 2 && ny <= y + h - 3)
            {
                if (branchCount < maxBranches && Random.Range(0, 100) < 40)
                {
                    if (x > 0 && tileData[ground, x - 1, ny] == null &&
                        tileData[addons, x - 1, ny - 1] != tileAtlas.tree)
                    {
                        PlaceTreeTile(x - 1, ny, list);
                        branchCount++;
                    }
                }

                if (branchCount < maxBranches && Random.Range(0, 100) < 40)
                {
                    if (x < worldSize.x && tileData[ground, x + 1, ny] == null &&
                        tileData[addons, x + 1, ny - 1] != tileAtlas.tree)
                    {
                        PlaceTreeTile(x + 1, ny, list);
                        branchCount++;
                    }
                }
            }
        }
    }

    // 根据柏林噪声生成地形高度
    private int GetHeight(int x) =>
        (int)(heightMin + heightMax * Mathf.PerlinNoise((x + seed) * heightScale, seed * heightScale));

    // 获取鼠标所指处瓦片坐标
    private Vector3Int GetTilePosUnderMouse()
    {
        var mousePos = Input.mousePosition;
        var worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        var cellPos = tilemaps[0].WorldToCell(worldPos);
        var x = cellPos.x;
        var y = cellPos.y;
        var layer = tileData[0, x, y] is null ? 2 : 0;
        return new Vector3Int(x, y, layer);
    }

    // 获取瓦片的世界中心坐标
    private Vector3 GetTileCenterPos(Vector3Int cellPos) => tilemaps[0].GetCellCenterWorld(cellPos);

    // 获取当前玩家所处的瓦片坐标
    private (int, int) GetPlayerCellPos()
    {
        var pos = tilemaps[0].WorldToCell(player.transform.position);
        return (pos.x, pos.y);
    }

    // 检测距离是否在玩家附近
    private bool IsWithinDistance()
    {
        var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        // tileWorldPos += new Vector3(0.5f, 0.5f, 0);  // 中心点
        mousePos.z = 0;
        var distance = Vector3.Distance(player.transform.position, mousePos);
        return distance <= maxDigDistance;
    }

    // 挖掘方块
    private void DigBlock()
    {
        if (!isDigging)
        {
            // 按下鼠标，开始挖掘
            if (actions.Dig.IsPressed() && IsWithinDistance())
            {
                var pos = GetTilePosUnderMouse();
                var tile = tileData[pos.z, pos.x, pos.y];
                if (tile is not null && tile.isDestructible && tile.CanBeDug(selectedItem))
                {
                    lockedPos = pos;
                    digClock.SetCoolDownTime(tile.digTime);
                    digClock.Reset();
                    isDigging = true;
                }
            }
        }
        else
        {
            var cellPos = GetTilePosUnderMouse();
            // 如果鼠标松开了，或者鼠标移开，则停止挖掘
            if (actions.Dig.WasReleasedThisFrame() || lockedPos != cellPos || !IsWithinDistance())
            {
                isDigging = false;
                digClock.Reset();
            }
            else
            {
                // 计时
                digClock.Tick();
                // 判断是否挖掘完
                if (digClock.IsReady())
                {
                    var list = treeDict[lockedPos.x, lockedPos.y];
                    var pos = GetTileCenterPos(cellPos);
                    // 是否是树
                    if (list != null)
                    {
                        var layer = tileAtlas.tree.GetLayer();
                        TileClass tile = null;
                        foreach (var (i, j) in list)
                        {
                            tile = RemoveTile(layer, i, j);
                        }

                        // 将其从字典中移除
                        treeDict[lockedPos.x, lockedPos.y] = null;
                        var count = tile.dropCount * list.Count / 2;
                        dropItemManager.GenerateItem(tile.dropItem, count, pos);
                    }
                    else
                    {
                        var tile = RemoveTile(lockedPos.z, lockedPos.x, lockedPos.y);
                        // 判断是否有掉落物
                        if (tile.dropItem is not null)
                        {
                            dropItemManager.GenerateItem(tile.dropItem, tile.dropCount, pos);
                        }
                    }

                    isDigging = false;
                    digClock.Reset();
                }
            }
        }
    }

    // 喝药水
    private void DrinkPotion()
    {
        // 如果当前选择的不是药水，则返回
        if (selectedItem is not Potion potion) return;
        // 如果当前是耐药性，则也不能喝药水
        if (potion.isHealType && !player.allowHeal) return;

        if (!isDrinking)
        {
            // 开始计时
            if (actions.Dig.IsPressed())
            {
                digClock.SetCoolDownTime(1f);
                digClock.Reset();
                isDrinking = true;
            }
        }
        else
        {
            // 如果鼠标松开则停止饮用
            if (actions.Dig.WasReleasedThisFrame())
            {
                isDrinking = false;
                digClock.Reset();
            }
            else
            {
                // 计时
                digClock.Tick();
                // 判断是否喝完
                if (digClock.IsReady())
                {
                    potion.Drink();
                    InventoryManager.instance.AddSelectedItemCount(-1);
                    isDrinking = false;
                    digClock.Reset();
                }
            }
        }
    }

    // 放置物品
    private void PlaceBlock()
    {
        if (!actions.Place.WasPressedThisFrame()) return;
        // 如果瓦片为空，则不能放置
        if (selectedItem?.placeTile is null) return;
        var pos = GetTilePosUnderMouse();
        var tile = tileData[pos.z, pos.x, pos.y];
        // 如果放置处有方块，则也不能放置
        if (tile is not null) return;
        // 检测周围是否有方块（只在 Ground 层中检测）
        const int layer = (int)Layers.Ground;
        var flag = false;
        foreach (var (i, j) in dirs)
        {
            if (tileData[layer, pos.x + i, pos.y + j] == null) continue;
            flag = true;
            break;
        }

        // 如果周围没有方块，则不能放置
        if (!flag) return;
        // 放置方块
        PlaceTile(selectedItem.placeTile, pos.x, pos.y);
        // 减少物品
        InventoryManager.instance.AddSelectedItemCount(-1);
    }

    // 判断玩家周围是否有合成台
    public void UpdateCraft(out bool hasCraft, out bool hasFurnace, out bool hasAnvil)
    {
        // 设定初值
        hasCraft = false;
        hasFurnace = false;
        hasAnvil = false;
        // 获取玩家所在的瓦片坐标
        var (px, py) = GetPlayerCellPos();
        const int layer = (int)Layers.Addons;
        const int range = 2;
        // 判断玩家周围是否有对应工具方块
        for (var x = px - range; x <= px + range; x++)
        {
            for (var y = py - range; y <= py + range; y++)
            {
                if (x < 0 || x >= worldSize.x || y < 0 || y >= worldSize.y) continue;
                var tile = tileData[layer, x, y];
                if (tile is null || tile.dropItem is null) continue;
                var type = tile.dropItem.type;
                if (type == ItemType.工作台) hasCraft = true;
                if (type == ItemType.熔炉) hasFurnace = true;
                if (type == ItemType.铁砧) hasAnvil = true;
            }
        }
    }

    /* 敌对生物相关 */
    // 在玩家附近生成一个僵尸
    public void GenerateEnemy()
    {
        var (px, py) = GetPlayerCellPos();
        while (true)
        {
            // 生成在玩家左边还是右边
            var dir = Random.Range(0, 2) == 1 ? 1 : -1;
            // 生成的距离
            var dis = Random.Range(6, 10);
            var x = px + dir * dis;
            if (x < 0 || x >= worldSize.x) continue;
            var y = GetHeight(x);
            // 生成一个僵尸
            var zombie = (Zombie)enemyPool.Take(new Vector3(x, y + 1, 0));
            zombie.Init();
            break;
        }
    }

    // 回收实体
    public void ReturnEnemy(Enemy enemy)
    {
        enemyPool.Return(enemy);
    }

}
