using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class PlayerMoving : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody2D rb;
    private TrailRenderer tr;
    
    [Header("الأدوات والقدرات")]
    public Tilemap wallTilemap;
    private bool canBreakWall = true;
    private Vector2 lastDirection = Vector2.right;

    [Header("الداش")]
    private bool CanDash = true;
    private bool IsDashing;
    public float DashingPower = 24f;
    public float DashingTime = 0.2f;
    public float DashingCoolDown = 1f;

    [Header("الأغراض")]
    private bool YouHaveTheKey = false;
    public TMP_Text HaveTheKey;
    public bool isInvisible = false; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        tr = GetComponent<TrailRenderer>();
        if (HaveTheKey != null) HaveTheKey.text = "";
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (IsDashing) return;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame) {
            rb.linearVelocity = Vector2.up * speed;
            lastDirection = Vector2.up; 
        }
        if (Keyboard.current.downArrowKey.wasPressedThisFrame) {
            rb.linearVelocity = Vector2.down * speed;
            lastDirection = Vector2.down;
        }
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame) {
            rb.linearVelocity = Vector2.left * speed;
            lastDirection = Vector2.left;
        }
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame) {
            rb.linearVelocity = Vector2.right * speed;
            lastDirection = Vector2.right;
        }

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && CanDash) 
            StartCoroutine(Dash());

        if (Keyboard.current.fKey.wasPressedThisFrame && canBreakWall)
        {
            BreakWallInFront();
        }
    }

    void BreakWallInFront()
    {
        if (wallTilemap == null) return;

        Vector3 targetPos = transform.position + (Vector3)lastDirection;
        Vector3Int cellPos = wallTilemap.WorldToCell(targetPos);

        if (wallTilemap.HasTile(cellPos))
        {
            wallTilemap.SetTile(cellPos, null); 
            canBreakWall = false;
            
            // 🔊 صوت تكسير الجدار
            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX(AudioManager.instance.breakWallSound); 
            
            Debug.Log("🔨 Boom! Wall broken.");
        }
    }

    private IEnumerator Dash()
    {
        CanDash = false;
        IsDashing = true;
        if (rb.linearVelocity != Vector2.zero) rb.linearVelocity = rb.linearVelocity.normalized * DashingPower;
        if (tr != null) tr.emitting = true;
        yield return new WaitForSeconds(DashingTime);
        if (tr != null) tr.emitting = false;
        if (rb.linearVelocity != Vector2.zero) rb.linearVelocity = rb.linearVelocity.normalized * speed;
        IsDashing = false;
        yield return new WaitForSeconds(DashingCoolDown);
        CanDash = true;
    }

    IEnumerator ActivatePotion() {
        isInvisible = true;
        GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies) Physics2D.IgnoreCollision(GetComponent<Collider2D>(), enemy.GetComponent<Collider2D>(), true);
        yield return new WaitForSeconds(10f);
        GetComponent<SpriteRenderer>().color = Color.white;
        foreach (GameObject enemy in enemies) if(enemy != null) Physics2D.IgnoreCollision(GetComponent<Collider2D>(), enemy.GetComponent<Collider2D>(), false);
        isInvisible = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Key")) 
        {
            collision.gameObject.SetActive(false);
            YouHaveTheKey = true;
            if (HaveTheKey != null) HaveTheKey.text = "You Found Key!";
            
            // 🔊 صوت المفتاح
            if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.keyCollectSound);
        }
        else if (collision.CompareTag("Chest")) 
        {
            if (YouHaveTheKey) 
            {
                if (HaveTheKey != null) HaveTheKey.text = "YOU WIN! 🎉";
                
                // 🔊 صوت الفوز
                if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.winSound);
                
                Invoke("RestartGame", 1.5f);
            } 
            else if (HaveTheKey != null) 
            {
                HaveTheKey.text = "Need Key First! 🔒";
            }
        }
        else if (collision.CompareTag("Potion")) 
        {
            StartCoroutine(ActivatePotion());
            Destroy(collision.gameObject);
            
            // 🔊 صوت البوشن
            if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.potionSound);
        }
    }

    void RestartGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}