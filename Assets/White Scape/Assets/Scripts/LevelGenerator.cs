using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelGenerator : MonoBehaviour
{
    [Header("إعدادات المتاهة")]
    public int width = 45; // خليته 45 زي ما طلبت
    public int height = 45;
    
    [Header("الأدوات")]
    public Tilemap wallTilemap;
    public TileBase wallTile;
    public Transform player;

    [Header("الأغراض والوحوش")]
    public GameObject keyPrefab;
    public GameObject chestPrefab;
    public GameObject enemyPrefab;
    public GameObject potionPrefab; 
    
    [Header("إعدادات المسافات")]
    public float minEnemyDistance = 10f; // مسافة الوحش
    public float minKeyDistance = 25f;   // (1) مسافة المفتاح الجديدة (زدتها لك)

    private bool[,] visited;
    private List<Vector2Int> emptySpots = new List<Vector2Int>();

    void Start()
    {
        GenerateMaze();
    }

    void GenerateMaze()
    {
        wallTilemap.ClearAllTiles();
        emptySpots.Clear();

        string[] tagsToClean = { "Key", "Chest", "Enemy", "Potion" }; 
        foreach (string tag in tagsToClean)
        {
            GameObject[] oldObjs = GameObject.FindGameObjectsWithTag(tag);
            foreach (var obj in oldObjs) Destroy(obj);
        }

        // بناء الجدران
        for (int x = -1; x <= width; x++)
        {
            for (int y = -1; y <= height; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x, y, 0), wallTile);
            }
        }

        visited = new bool[width, height];
        Dig(0, 0);

        if (player != null)
            player.position = wallTilemap.GetCellCenterWorld(new Vector3Int(0, 0, 0));

        // ---------------------------------------------------------
        // (2) هنا التغيير: نستخدم الدالة الجديدة للمفتاح
        // ---------------------------------------------------------
        SpawnKeyFarAway(); 

        // البوشن نخليه عشوائي عادي (ممكن يكون قريب هدية)
        PlaceObject(potionPrefab); 

        // وضع الكنز الثابت
        int chestX = width - 2; 
        int chestY = 0; 
        wallTilemap.SetTile(new Vector3Int(chestX, chestY, 0), null);
        wallTilemap.SetTile(new Vector3Int(chestX - 1, chestY, 0), null);
        Vector3 chestPos = wallTilemap.GetCellCenterWorld(new Vector3Int(chestX, chestY, 0));
        Instantiate(chestPrefab, chestPos, Quaternion.identity);

        // وضع الوحش بعيد
        SpawnEnemyFarAway();
    }

    // (3) دالة وضع المفتاح البعيد (الجديدة)
    void SpawnKeyFarAway()
    {
        if (keyPrefab == null || emptySpots.Count == 0) return;

        // نحاول 50 مرة نلاقي مكان بعيد جداً
        for (int i = 0; i < 50; i++)
        {
            int randomIndex = Random.Range(0, emptySpots.Count);
            Vector2Int spot = emptySpots[randomIndex];
            Vector3 worldPos = wallTilemap.GetCellCenterWorld(new Vector3Int(spot.x, spot.y, 0));
            
            // نحسب المسافة عن اللاعب
            float dist = Vector3.Distance(worldPos, player.position);
            
            // شرط المسافة للمفتاح
            if (dist > minKeyDistance)
            {
                Instantiate(keyPrefab, worldPos, Quaternion.identity);
                emptySpots.RemoveAt(randomIndex); // نحذف المكان عشان ما يجي شي فوقه
                return; // لقينا مكان وخلصنا
            }
        }

        // احتياط: لو (بالصدفة) ما لقينا مكان بعيد بعد 50 محاولة، حطه في أي مكان عشوائي
        PlaceObject(keyPrefab);
    }

    void SpawnEnemyFarAway()
    {
        if (enemyPrefab == null || emptySpots.Count == 0) return;
        for (int i = 0; i < 50; i++) // زدنا المحاولات لـ 50 عشان الخريطة كبيرة
        {
            int randomIndex = Random.Range(0, emptySpots.Count);
            Vector2Int spot = emptySpots[randomIndex];
            Vector3 worldPos = wallTilemap.GetCellCenterWorld(new Vector3Int(spot.x, spot.y, 0));
            float dist = Vector3.Distance(worldPos, player.position);
            
            if (dist > minEnemyDistance)
            {
                Instantiate(enemyPrefab, worldPos, Quaternion.identity);
                // ما حذفنا المكان هنا عشان عادي الوحش يجي فوق بوشن مثلاً
                return;
            }
        }
    }

    void Dig(int x, int y)
    {
        visited[x, y] = true;
        wallTilemap.SetTile(new Vector3Int(x, y, 0), null);
        if(x != 0 || y != 0) emptySpots.Add(new Vector2Int(x, y));
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.right, Vector2Int.left };
        Shuffle(directions);
        foreach (var dir in directions)
        {
            int nextX = x + (dir.x * 2);
            int nextY = y + (dir.y * 2);
            if (IsInBounds(nextX, nextY) && !visited[nextX, nextY])
            {
                wallTilemap.SetTile(new Vector3Int(x + dir.x, y + dir.y, 0), null);
                emptySpots.Add(new Vector2Int(x + dir.x, y + dir.y));
                Dig(nextX, nextY);
            }
        }
    }

    void PlaceObject(GameObject prefab)
    {
        if (emptySpots.Count > 0 && prefab != null)
        {
            int randomIndex = Random.Range(0, emptySpots.Count);
            Vector2Int spot = emptySpots[randomIndex];
            Vector3 worldPos = wallTilemap.GetCellCenterWorld(new Vector3Int(spot.x, spot.y, 0));
            Instantiate(prefab, worldPos, Quaternion.identity);
            emptySpots.RemoveAt(randomIndex);
        }
    }

    void Shuffle(Vector2Int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Vector2Int temp = array[i];
            int r = Random.Range(i, array.Length);
            array[i] = array[r];
            array[r] = temp;
        }
    }

    bool IsInBounds(int x, int y) => x >= 0 && x < width && y >= 0 && y < height;
}