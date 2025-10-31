using UnityEngine;
using System.Collections; // ต้องใช้อันนี้สำหรับ Coroutines
// using UnityEngine.SceneManagement; // อาจจะใช้สำหรับการโหลดฉาก Game Over

public class PlayerController : MonoBehaviour
{
    // === สถิติและความเสียหาย ===
    [Header("Health & Damage")]
    public int maxHealth = 3;
    private int currentHealth;
    private bool isDead = false;
    private bool isInvulnerable = false; // สถานะเป็นอมตะชั่วคราว
    public float invulnerabilityDuration = 1.0f; // ระยะเวลาเป็นอมตะ (วินาที)
    
    // === องค์ประกอบ ===
    private Animator anim;
    private SpriteRenderer spriteRenderer; 
    
    void Start()
    {
        // กำหนดค่าเริ่มต้น
        currentHealth = maxHealth;
        
        // รับ Component ที่จำเป็น
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (anim == null) Debug.LogError("Player Animator not found!");
        if (spriteRenderer == null) Debug.LogError("Player SpriteRenderer not found!");
    }
    
    // ฟังก์ชันรับความเสียหายจากภายนอก (ศัตรูเรียกใช้)
    // *** ตอบโจทย์: เมื่อตัวละครผู้เล่นได้รับความเสียหาย ให้ทำการลดเลือดและเล่นอนิเมชั่น ***
    public void TakeDamage(int damage)
    {
        // ป้องกันไม่ให้รับดาเมจซ้ำซ้อนในช่วง Invulnerable
        if (isInvulnerable || isDead) return;

        currentHealth -= damage;
        Debug.Log("Player Health reduced. Current HP: " + currentHealth);
        
        // เล่นอนิเมชั่นความเสียหาย (Hurt Animation)
        anim.SetTrigger("Hurt"); 

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // เริ่มช่วงเป็นอมตะชั่วขณะ และเล่นการกระพริบ
            StartCoroutine(StartInvulnerability());
        }
    }
    
    // Coroutine สำหรับการจัดการช่วง Invulnerability (กระพริบ)
    IEnumerator StartInvulnerability()
    {
        isInvulnerable = true;
        float elapsed = 0f;
        
        // Effect การกระพริบ
        while (elapsed < invulnerabilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled; // สลับการแสดงผล
            yield return new WaitForSeconds(0.1f); // กระพริบทุก 0.1 วินาที
            elapsed += 0.1f;
        }

        spriteRenderer.enabled = true; // ตรวจสอบให้แน่ใจว่ากลับมาแสดงผล
        isInvulnerable = false;
    }

    private void Die()
    {
        isDead = true;
        // หยุดการเคลื่อนไหว (ถ้ามี Rigidbody2D)
        if (GetComponent<Rigidbody2D>() != null) GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        
        // เล่นอนิเมชั่นตาย
        anim.SetTrigger("Die"); 
        
        // *** ในส่วนนี้สามารถใส่โค้ด SceneManager.LoadScene("GameOverName") ได้ ***
    }
}