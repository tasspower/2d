using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Enemy Stats")]
    public int attackDamage = 1; // ดาเมจที่ศัตรูทำ
    public float patrolSpeed = 1.5f; // ความเร็วในการเดิน
    public float patrolTime = 3f; // เวลาที่จะเดินในทิศทางหนึ่งก่อนเปลี่ยนทิศ

    // === องค์ประกอบ ===
    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    // === สถานะการเดิน ===
    private float patrolTimer;
    private bool movingRight = true; 

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        patrolTimer = patrolTime;
    }

    void Update()
    {
        HandlePatrolMovement();
    }
    
    // *** ตอบโจทย์: ทำอนิเมชั่นการเดินของ Enemy ***
    void HandlePatrolMovement()
    {
        // ลดเวลา Timer
        patrolTimer -= Time.deltaTime;

        if (patrolTimer <= 0)
        {
            // หมดเวลา เปลี่ยนทิศทาง
            movingRight = !movingRight;
            patrolTimer = patrolTime; // รีเซ็ตเวลา
        }
        
        // กำหนดทิศทางและควบคุม Sprite
        Vector2 movement = movingRight ? Vector2.right : Vector2.left;
        rb.velocity = new Vector2(movement.x * patrolSpeed, rb.velocity.y);

        // กลับด้าน Sprite ตามทิศทางเดิน
        spriteRenderer.flipX = !movingRight; // (อาจจะต้องปรับค่า True/False นี้ ขึ้นอยู่กับว่า Sprite ต้นฉบับหันไปทางไหน)
        
        // สั่งให้ Animator เล่นอนิเมชั่น 'Walk'
        anim.SetBool("IsWalking", true);
    }
    
    // *** ตอบโจทย์: ทำให้ตัวละครได้รับความเสียหายจากศัตรู ***
    private void OnCollisionStay2D(Collision2D collision)
    {
        // ตรวจสอบว่าชนกับผู้เล่นหรือไม่ (ต้องแน่ใจว่า GameObject ผู้เล่นมี Tag เป็น "Player")
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            
            if (player != null)
            {
                // เรียกใช้ฟังก์ชัน TakeDamage ในสคริปต์ Player
                player.TakeDamage(attackDamage);
            }
        }
    }
}