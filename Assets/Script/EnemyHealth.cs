using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100; // Nilai di Inspector ini akan jadi darah dasar di Malam 1
    private int currentHealth;
    
    private EnemyFlying enemyScript; 
    private Animator anim; 
    private Collider2D col; 
    private bool isDead = false; 

    [Header("Pengaturan Hadiah (Kill Reward)")]
    [Tooltip("Jumlah tambahan darah maksimal yang didapatkan player saat monster ini mati")]
    public int hadiahDarah = 20;

    [Tooltip("Jumlah tambahan attack damage yang didapatkan player saat monster ini mati")]
    public int hadiahAttack = 15;

    void Start()
    {
        // --- LOGIKA PROGRESSI DARAH MONSTER ---
        int tambahanMalam = TimeManager.currentNight - 1;
        maxHealth += (tambahanMalam * 30); 

        currentHealth = maxHealth;
        enemyScript = GetComponent<EnemyFlying>(); 
        anim = GetComponent<Animator>(); 
        col = GetComponent<Collider2D>(); 
    }

    public void TakeDamage(int damage, Transform posisiPlayer)
    {
        if (isDead) return; 

        currentHealth -= damage;
        Debug.Log("Kena serang! Darah serangga sisa: " + currentHealth);

        if (enemyScript != null)
        {
            enemyScript.KenaPukul(posisiPlayer);
        }

        if (currentHealth <= 0)
        {
            Die(posisiPlayer); 
        }
    }

    void Die(Transform posisiPlayer)
    {
        isDead = true;
        Debug.Log("Serangga Mati!");

        // ======================================================================
        // --- TAMBAHAN UNTUK SISTEM TAMAT (LAPOR SISA MUSUH KEMATIAN WAVE) ---
        // Kurangi jumlah musuh aktif di TimeManager setiap kali monster ini tewas
        // ======================================================================
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.EnemyKilled();
        }

        // --- SISTEM REWARD PERMANEN UNTUK PLAYER (BISA DIATUR DI UNITY) ---
        if (posisiPlayer != null)
        {
            PlayerHealth playerHealth = posisiPlayer.GetComponent<PlayerHealth>();
            PlayerController playerController = posisiPlayer.GetComponent<PlayerController>();

            if (playerHealth != null) 
            {
                // Menggunakan variabel hadiahDarah dari Inspector
                playerHealth.DapatBonusDarah(hadiahDarah); 
            }
            
            if (playerController != null) 
            {
                // Menggunakan variabel hadiahAttack dari Inspector
                playerController.DapatBonusAttack(hadiahAttack); 
            }
        }

        // 1. Pemicu animasi mati di Animator
        if (anim != null)
        {
            anim.SetTrigger("Die");
        }

        // 2. Beri tahu skrip terbang untuk mengaktifkan gravitasi jatuh
        if (enemyScript != null)
        {
            enemyScript.SetMatiJatuh();
        }

        // 3. Matikan collider agar player tidak tersangkut monster yang jatuh terkapar
        if (col != null)
        {
            col.enabled = false;
        }

        // 4. Hancurkan objek permanen setelah delay 1.5 detik
        Destroy(gameObject, 1.5f); 
    }
}