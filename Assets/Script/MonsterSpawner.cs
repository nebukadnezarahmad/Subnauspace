using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("Referensi Objek")]
    public GameObject monsterPrefab; 
    public Transform playerTransform; 

    [Header("Pengaturan Jarak Kanan/Kiri")]
    public float spawnDistance = 5f; 

    [Header("Pengaturan Ketinggian (Sumbu Y)")]
    [Tooltip("Semakin besar angkanya, monster akan muncul semakin tinggi di atas player")]
    public float spawnHeightOffset = 2f; 

    private void Start()
    {
        if (TimeManager.Instance != null)
        {
            TimeManager.OnNightStarted += SpawnMonsters;
        }
        else
        {
            Debug.LogError("TimeManager tidak ditemukan di Scene!");
        }
    }

    private void OnDestroy()
    {
        TimeManager.OnNightStarted -= SpawnMonsters;
    }

    private void SpawnMonsters()
    {
        if (playerTransform == null || monsterPrefab == null)
        {
            Debug.LogWarning("Player atau Monster Prefab belum dimasukkan!");
            return;
        }

        // 1. Ambil posisi player saat ini
        Vector3 playerPos = playerTransform.position;

        // 2. Hitung posisi kanan dan kiri (Sumbu X)
        Vector3 spawnPositionRight = playerPos + (Vector3.right * spawnDistance);
        Vector3 spawnPositionLeft = playerPos - (Vector3.right * spawnDistance);

        // 3. Tambahkan ketinggian agar monster terbang tidak di tanah (Sumbu Y)
        spawnPositionRight.y += spawnHeightOffset;
        spawnPositionLeft.y += spawnHeightOffset;

        // 4. Spawn monster di posisi baru yang lebih tinggi
        Instantiate(monsterPrefab, spawnPositionRight, Quaternion.identity);
        Instantiate(monsterPrefab, spawnPositionLeft, Quaternion.identity);

        // ======================================================================
        // --- TAMBAHAN UNTUK SISTEM TAMAT (ELIMINASI MUSUH LAST WAVE) ---
        // Karena sistem menelurkan 2 monster sekaligus, tambahkan nilainya ke TimeManager
        // ======================================================================
        TimeManager.enemyCount += 2;

        Debug.Log($"Malam tiba! Spawn monster di kanan-kiri dengan ketinggian +{spawnHeightOffset}. Total musuh aktif: {TimeManager.enemyCount}");
    }
}