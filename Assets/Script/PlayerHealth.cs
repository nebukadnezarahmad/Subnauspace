using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Referensi UI Game Over")]
    public GameOverManager gameOverManager; // Seret GameOverCanvas ke kolom ini di Inspector

    void Start()
    {
        currentHealth = maxHealth; 
    }

    public void TakeDamage(int amount)
    {
        // Mencegah terkena hit berulang setelah mati
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        
        // --- LOG INDIKATOR DARAH DI CONSOLE ---
        // Menggunakan Rich Text agar teks berwarna-warni dan mudah dipantau di Console Unity
        Debug.Log($"<color=orange><b>[DISERANG!]</b></color> Player menerima <color=yellow>{amount} Damage</color>. " +
                  $"Sisa Darah: <color=red><b>{currentHealth} / {maxHealth}</b></color>");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // --- FUNGSI HADIAH TAMBAHAN DARAH (KILL REWARD) ---
    // Fungsi ini yang sebelumnya hilang dan menyebabkan error compiler Unity
    public void DapatBonusDarah(int bonus)
    {
        maxHealth += bonus;      // Menambah kapasitas darah maksimal secara permanen
        currentHealth += bonus;  // Memulihkan darah saat ini sejumlah bonus tersebut
        
        Debug.Log($"<color=green><b>[REWARD HP]</b> Monster kalah! Max HP bertambah +{bonus}. " +
                  $"Kapasitas HP Baru: {currentHealth} / {maxHealth}</color>");
    }

    void Die()
    {
        // Menambahkan log penanda warna merah tebal saat player mati
        Debug.Log("<color=red><b>[MATI] Player telah mati! Pemicu layar Game Over dimulai.</b></color>");
        
        if (gameOverManager != null)
        {
            gameOverManager.SetupGameOver();
        }
        else
        {
            Debug.LogWarning("Script GameOverManager belum dihubungkan pada Inspector Player!");
        }
    }
}