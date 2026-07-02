using UnityEngine;
using UnityEngine.Rendering.Universal; 
using System; 

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    public static bool hasSword = false; 
    public static int currentNight = 1; 
    public static int enemyCount = 0; // Mencatat jumlah musuh yang sedang hidup di map

    public static event Action OnNightStarted;
    public static event Action OnDayStarted;

    [Header("Referensi UI Kemenangan (Tamat)")]
    public VictoryManager victoryManager; // Taruh VictoryCanvas ke kolom ini kelak

    [Header("Aset Background")]
    public SpriteRenderer dayBackground; 

    [Header("Pencahayaan Global (URP)")]
    public Light2D globalLight; 
    public Color dayColor = Color.white; 
    public Color nightColor = new Color(0.2f, 0.2f, 0.5f); 

    [Header("Pengaturan Durasi Siang (Detik)")]
    public float dayDuration = 20f;   
    public float transitionSpeed = 1f; 

    [Header("Status Waktu Saat Ini")]
    public bool isDay = true;
    private float timer;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        timer = dayDuration;
        currentNight = 1; 
        enemyCount = 0; 
    }

    void Update()
    {
        if (!hasSword) return; 

        // JIKA SIANG: Waktu berjalan mundur normal berdasarkan durasi detik
        if (isDay)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                MasukMalam();
            }
        }
        // JIKA MALAM: Tidak menggunakan timer sama sekali (Timer di-freeze)
        // Malam baru akan selesai lewat fungsi EnemyKilled() di bawah ketika enemyCount == 0

        ExecuteVisualTransition();
    }

    void MasukMalam()
    {
        isDay = false;
        OnNightStarted?.Invoke(); 
        Debug.Log($"<color=cyan><b>[WAVE STARTED]</b> Malam Ke-{currentNight} Dimulai! Menunggu semua musuh kalah...</color>");
    }

    // Fungsi otomatis yang akan dipanggil oleh EnemyHealth setiap kali ada monster yang mati
    public void EnemyKilled()
    {
        if (isDay) return; // Mencegah bug jika musuh mati di luar waktu malam

        enemyCount--;
        Debug.Log($"<color=white>Musuh hancur! Sisa musuh aktif di Map: {enemyCount}</color>");

        if (enemyCount <= 0)
        {
            enemyCount = 0; // Pengaman nilai di bawah 0
            SelesaikanMalam();
        }
    }

    void SelesaikanMalam()
    {
        // JIKA SUDAH SELESAI MALAM 3, MAKA TAMAT!
        if (currentNight >= 3)
        {
            TamatGame();
        }
        else
        {
            // Jika masih malam 1 atau 2, lanjut ke siang hari berikutnya
            currentNight++;
            isDay = true;
            timer = dayDuration; // Reset timer untuk siang berikutnya
            OnDayStarted?.Invoke(); 
            Debug.Log($"<color=yellow><b>[WAVE CLEAR]</b> Semua musuh mati! Bersiap masuk ke Siang Hari Malam ke-{currentNight}.</color>");
        }
    }

    void TamatGame()
    {
        Time.timeScale = 0f; // Pause seluruh pergerakan game
        Debug.Log("<color=green><b>[VICTORY]</b> Selamat! Semua wave selesai dan kamu MENANG!</color>");
        
        if (victoryManager != null)
        {
            victoryManager.SetupVictory();
        }
        else
        {
            Debug.LogWarning("Script VictoryManager belum dihubungkan pada TimeManager!");
        }
    }

    void ExecuteVisualTransition()
    {
        Color targetLightColor = isDay ? dayColor : nightColor;
        float targetAlpha = isDay ? 1f : 0f;

        if (globalLight != null)
            globalLight.color = Color.Lerp(globalLight.color, targetLightColor, Time.deltaTime * transitionSpeed);

        if (dayBackground != null)
        {
            Color currentBgColor = dayBackground.color;
            currentBgColor.a = Mathf.MoveTowards(currentBgColor.a, targetAlpha, Time.deltaTime * transitionSpeed);
            dayBackground.color = currentBgColor;
        }
    }
}