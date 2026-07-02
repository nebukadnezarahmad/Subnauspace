using UnityEngine;

public class EnemyFlying : MonoBehaviour
{
    [Header("Pengaturan TARGET AI")]
    private Transform playerTarget;    

    [Header("Pengaturan Monster")]
    public float speed = 3f;
    public int damage = 10; // Nilai di Inspector ini akan jadi damage dasar di Malam 1
    public float knockbackForce = 8f;  
    public float stunTime = 0.25f;     

    [Header("Pengaturan Tinggi Terbang")]
    public float flyOffsetY = 1.5f; 

    [Header("Pengaturan Hit & Run (Maju Mundur)")]
    public float recoilTime = 0.4f;  // Berapa lama dia mundur setelah berhasil menyerang
    public float recoilSpeed = 5f;   // Kecepatan lompatan mundurnya

    private Rigidbody2D rb;
    private float stunTimer; 
    private float recoilTimer;       // Penghitung waktu mundur
    private bool sudahMati = false;
    
    private Vector2 arahKnockback; 
    private Vector2 arahRecoil;      // Arah lompatan mundur otomatis

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; 
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // --- LOGIKA PROGRESSI DAMAGE MUSUH ---
        // Malam 1: Tetap sesuai Inspector (10)
        // Malam 2: Damage + 5 (15)
        // Malam 3: Damage + 10 (20)
        int tambahanMalam = TimeManager.currentNight - 1;
        damage += (tambahanMalam * 5); 

        CariPlayer();
    }

    void CariPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }
    }

    void Update()
    {
        if (sudahMati) return; 

        if (playerTarget == null)
        {
            CariPlayer();
            return;
        }

        // 1. JIKA KENA TEBAS PLAYER (Prioritas Utama)
        if (stunTimer > 0)
        {
            stunTimer -= Time.deltaTime;
            rb.linearVelocity = arahKnockback; 
            return; 
        }

        // 2. JIKA BARU SAJA MENYERANG PLAYER (Mundur Sebentar)
        if (recoilTimer > 0)
        {
            recoilTimer -= Time.deltaTime;
            rb.linearVelocity = arahRecoil; 
            return;
        }

        // 3. LOGIKA MENGEJAR PLAYER
        Vector2 posisiTargetTerbang = new Vector2(playerTarget.position.x, playerTarget.position.y + flyOffsetY);
        Vector2 arahKePlayer = (posisiTargetTerbang - (Vector2)transform.position).normalized;
        rb.linearVelocity = arahKePlayer * speed;

        // 4. KUNCI ARAH HADAP
        float jarakX = transform.position.x - playerTarget.position.x;
        Vector3 scaler = transform.localScale;

        if (Mathf.Abs(jarakX) > 0.2f)
        {
            if (jarakX < 0) scaler.x = -Mathf.Abs(scaler.x); 
            else scaler.x = Mathf.Abs(scaler.x); 
            transform.localScale = scaler;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (sudahMati) return;

        if (other.CompareTag("Player"))
        {
            // MENCARI SCRIPT DI OBJEK UTAMA ATAU DI PARENT-NYA (ANTI-BUG HITBOX ANAK)
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                playerHealth = other.GetComponentInParent<PlayerHealth>();
            }

            if (playerHealth != null)
            {
                // Berikan Damage ke Player (Nilainya sudah otomatis naik jika malam bertambah)
                playerHealth.TakeDamage(damage);

                // --- LOGIKA HIT & RUN (MUNDUR SETELAH MENYERANG) ---
                recoilTimer = recoilTime; 

                float arahX = transform.position.x - other.transform.position.x;
                
                if (arahX > 0)
                {
                    arahRecoil = new Vector2(recoilSpeed, recoilSpeed * 0.5f);
                }
                else
                {
                    arahRecoil = new Vector2(-recoilSpeed, recoilSpeed * 0.5f);
                }
            }
        }
    }

    public void KenaPukul(Transform posisiPlayer)
    {
        if (sudahMati) return;

        stunTimer = stunTime; 
        recoilTimer = 0f; 

        float arahX = transform.position.x - posisiPlayer.position.x;

        if (arahX > 0) arahKnockback = new Vector2(knockbackForce, knockbackForce * 0.2f);
        else arahKnockback = new Vector2(-knockbackForce, knockbackForce * 0.2f);
    }

    public void SetMatiJatuh()
    {
        sudahMati = true;
        rb.bodyType = RigidbodyType2D.Dynamic; 
        rb.gravityScale = 2.5f; 
        rb.constraints = RigidbodyConstraints2D.None; 
        rb.AddTorque(4f, ForceMode2D.Impulse); 
    }
}