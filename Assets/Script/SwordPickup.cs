using UnityEngine;

public class SwordPickup : MonoBehaviour
{
    [Header("Pengaturan Tempat Spawn (Random)")]
    public float minX = -16f; // Disesuaikan dengan batas kiri map kamu
    public float maxX = 16f;  // Disesuaikan dengan batas kanan map kamu
    public float groundY = -3.6f; // Posisi Y tanah kamu

    [Header("Jarak Aman Minimal Dari Player")]
    public float minSpawnDistance = 5f; // Pedang WAJIB berjarak minimal 5 meter dari player

    [Header("Referensi UI Indikator")]
    public GameObject indicatorUI; // Taruh objek Teks UI "Tekan E..." di sini

    private bool isPlayerNearby = false;
    private Animator playerAnimator; 

    void Start()
    {
        // 1. Cari posisi Player terlebih dahulu saat game dimulai
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        float randomX = 0f;

        if (playerObj != null)
        {
            float playerX = playerObj.transform.position.x;
            int batasanLooping = 100; // Mencegah Unity crash jika terjadi loop tanpa henti
            int percobaan = 0;

            // 2. Lakukan pengacakan selama jarak pedang ke player masih terlalu dekat
            do
            {
                randomX = Random.Range(minX, maxX);
                percobaan++;
            } 
            while (Mathf.Abs(randomX - playerX) < minSpawnDistance && percobaan < batasanLooping);
            
            Debug.Log($"[SPAWN] Pedang berhasil di-spawn di X: {randomX} setelah {percobaan}x percobaan acak.");
        }
        else
        {
            // Jika Player tidak ditemukan, acak biasa saja
            randomX = Random.Range(minX, maxX);
        }

        // 3. Terapkan posisi acak yang aman dan rotasi miring
        transform.position = new Vector3(randomX, groundY, 0f);
        transform.rotation = Quaternion.Euler(0f, 0f, 45f);
        
        // 4. Pastikan teks indikator mati saat awal game
        if (indicatorUI != null) 
            indicatorUI.SetActive(false);

        TimeManager.hasSword = false;
    }

    void Update()
    {
        // Jika Player berada di dekat pedang dan menekan tombol E
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            ClaimSword();
        }
    }

    void ClaimSword()
    {
        Debug.Log("<color=green><b>[PEDANG DIAMBIL]</b> Animasi Player berubah menjadi IsArmed = True!</color>");
        
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("isArmed", true);
        }

        // Aktifkan jalannya waktu di TimeManager
        TimeManager.hasSword = true;

        // Matikan UI Indikator
        if (indicatorUI != null) 
            indicatorUI.SetActive(false);

        // Hancurkan objek pedang di tanah
        Destroy(gameObject);
    }

    // --- SENSOR DETEKSI JARAK PLAYER ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerHealth>() != null)
        {
            isPlayerNearby = true;
            
            playerAnimator = other.GetComponent<Animator>();
            if (playerAnimator == null)
            {
                playerAnimator = other.GetComponentInParent<Animator>();
            }

            if (indicatorUI != null) 
                indicatorUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerHealth>() != null)
        {
            isPlayerNearby = false;
            if (indicatorUI != null) 
                if (indicatorUI != null) indicatorUI.SetActive(false);
        }
    }
}