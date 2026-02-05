using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class EnemyAI : MonoBehaviour
{
    [Header("إعدادات الحركة")]
    public float chaseSpeed = 3.5f;   
    public float patrolSpeed = 2f;    
    public float detectionRange = 5f; 
    public float changeDirectionTime = 2f; 
    private float moveTimer;

    [Header("إعدادات الرعب (جديد)")]
    public float respawnTime = 15f; 
    private float currentRespawnTimer;
    public float minSpawnDistance = 5f; 
    public float maxSpawnDistance = 10f; 

    // --- (1) هذه المتغيرات كانت ناقصة وأضفتها لك ---
    public int mazeWidth = 45; 
    public int mazeHeight = 45;
    // ---------------------------------------------
    
    private AudioSource enemyAudio;
    private Tilemap wallTilemap; 
    public Transform player;
    private Rigidbody2D rb;
    private Vector2 movementDirection; 
    private PlayerMoving playerScript;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyAudio = GetComponent<AudioSource>();
        
        currentRespawnTimer = respawnTime;

        GameObject grid = GameObject.Find("Grid");
        if (grid != null)
        {
            foreach(var t in grid.GetComponentsInChildren<Tilemap>())
            {
                if (t.GetComponent<TilemapCollider2D>() != null)
                {
                    wallTilemap = t;
                    break;
                }
            }
        }
        
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) 
            {
                player = p.transform;
                playerScript = p.GetComponent<PlayerMoving>();
            }
        }
        
        moveTimer = changeDirectionTime;
        PickRandomDirection();
    }

    void Update()
    {
        if (player == null) return;

        bool isPlayerHidden = (playerScript != null && playerScript.isInvisible);
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < detectionRange && !isPlayerHidden)
        {
            // 🚨 حالة الهجوم
            if (enemyAudio != null && !enemyAudio.isPlaying)
            {
                enemyAudio.Play();
            }

            currentRespawnTimer = respawnTime;

            Vector2 direction = (player.position - transform.position).normalized;
            Move(direction, chaseSpeed);
        }
        else
        {
            // 🚶 حالة التمشية
            if (enemyAudio != null && enemyAudio.isPlaying)
            {
                enemyAudio.Stop();
            }

            Patrol();

            currentRespawnTimer -= Time.deltaTime;
            if (currentRespawnTimer <= 0)
            {
                TeleportNearPlayer(); 
                currentRespawnTimer = respawnTime;
            }
        }
    }

    void TeleportNearPlayer()
    {
        if (wallTilemap == null || player == null) return;

        for (int i = 0; i < 20; i++) 
        {
            Vector2 randomOffset = Random.insideUnitCircle.normalized * Random.Range(minSpawnDistance, maxSpawnDistance);
            Vector3 targetPos = player.position + (Vector3)randomOffset;
            Vector3Int cellPos = wallTilemap.WorldToCell(targetPos);

            // الآن هذا الشرط سيعمل بشكل صحيح لأن المتغيرات موجودة
            bool insideMap = (cellPos.x > 0 && cellPos.x < mazeWidth) && 
                             (cellPos.y > 0 && cellPos.y < mazeHeight);

            bool noWall = !wallTilemap.HasTile(cellPos);

            if (insideMap && noWall)
            {
                transform.position = wallTilemap.GetCellCenterWorld(cellPos);
                PickRandomDirection();
                Debug.Log("👻 Monster Spawned Inside!");
                return;
            }
        }
    }

    void Move(Vector2 dir, float s) { rb.linearVelocity = dir * s; }

    void Patrol()
    {
        Move(movementDirection, patrolSpeed);
        moveTimer -= Time.deltaTime;
        if (moveTimer <= 0) { PickRandomDirection(); moveTimer = changeDirectionTime; }
    }
    
    void PickRandomDirection()
    {
        int dir = Random.Range(0, 4);
        switch (dir) {
            case 0: movementDirection = Vector2.up; break;
            case 1: movementDirection = Vector2.down; break;
            case 2: movementDirection = Vector2.left; break;
            case 3: movementDirection = Vector2.right; break;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
             if (player != null && Vector2.Distance(transform.position, player.position) > detectionRange)
                 PickRandomDirection();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (playerScript != null && playerScript.isInvisible) return;
            
            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX(AudioManager.instance.loseSound);

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}