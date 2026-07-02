using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Pengaturan Pergerakan")]
    public float speed = 5f;
    private float moveInput;
    
    [Header("Pengaturan Lompat")]
    public float jumpForce = 12f;
    private bool isGrounded;
    public LayerMask whatIsGround; // Jangan lupa set layer "Ground" di tanahmu

    [Header("Pengaturan Serangan (Combat)")]
    public Transform attackPoint;    // Titik pusat tebasan pedang (Objek kosong)
    public float attackRange = 0.5f; // Jarak jangkauan pedang (Besar lingkaran radar)
    public LayerMask enemyLayers;    // Penentu layer mana yang dianggap musuh
    public int attackDamage = 10;    // Jumlah damage yang diberikan ke musuh (Bisa bertambah dari kill reward)

    [Header("Sistem UI Hotbar (Pop-Up)")]
    public RectTransform slotTanganUI;  // Tarik objek UI Slot 1 (Tangan Kosong) ke sini
    public RectTransform slotSenjataUI; // Tarik objek UI Slot 2 (Pedang/Senjata) ke sini
    public float activeScale = 1.2f;    // Ukuran bar saat membesar (aktif)
    public float normalScale = 1.0f;    // Ukuran bar normal

    // Komponen Internal
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    private Animator anim;
    
    // Status Karakter
    private bool isArmed = false;
    private bool hadapKanan = true; // Variabel memori agar karakter ingat arah terakhirnya

    void Start()
    {
        // Mengambil semua komponen yang menempel di Player
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();

        // Mengatur tampilan awal UI saat game baru dimulai (Tangan aktif)
        UpdateHotbarUI();
    }

    void Update()
    {
        // ==========================================
        // 1. PERGERAKAN & HADAP KARAKTER (FIX SERANGAN KEBALIK)
        // ==========================================
        moveInput = Input.GetAxis("Horizontal"); // A/D atau Panah Kiri/Kanan
        
        // Mengirim data kecepatan ke Animator untuk memicu animasi jalan
        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(moveInput));
        }

        // Catat arah terakhir berdasarkan tombol yang ditekan
        if (moveInput > 0)      hadapKanan = true;  // Sedang jalan ke kanan
        else if (moveInput < 0) hadapKanan = false; // Sedang jalan ke kiri

        // Cek apakah saat ini karakter sedang memutar animasi mengayun pedang
        bool sedangSerang = anim != null && anim.GetCurrentAnimatorStateInfo(0).IsName("Player_Swing");

        // Logika Pintar Flip Gambar:
        if (sedangSerang)
        {
            // Karena sprite AYUNAN bawaannya kebalik, kita balik logika flip-nya khusus saat menyerang
            spriteRenderer.flipX = hadapKanan ? false : true;
        }
        else
        {
            // Jika sedang TIDAK menyerang (Idle/Walk), gunakan aturan normal bawaan gamemu
            spriteRenderer.flipX = hadapKanan ? true : false;
        }
        
        // ==========================================
        // 2. DETEKSI TANAH & LOMPAT
        // ==========================================
        // Mengecek apakah kaki karakter (box collider) menyentuh tanah
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0f, Vector2.down, 0.1f, whatIsGround);
        isGrounded = hit.collider != null;

        // Jika pencet Spasi dan sedang di tanah, maka lompat
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // ==========================================
        // 3. SISTEM GANTI SENJATA & UI HOTBAR (SUDAH DIKUNCI)
        // ==========================================
        if (Input.GetKeyDown(KeyCode.Alpha1)) // Jika tekan Angka 1 di keyboard
        {
            isArmed = false;
            if (anim != null) anim.SetBool("isArmed", false);
            UpdateHotbarUI(); // Panggil efek pop-up UI
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2)) // Jika tekan Angka 2 di keyboard
        {
            // --- GERBANG VALIDASI PEDANG ---
            // Hanya izinkan ganti ke pedang jika TimeManager menyatakan pedang SUDAH KLAIM
            if (TimeManager.hasSword)
            {
                isArmed = true;
                if (anim != null) anim.SetBool("isArmed", true);
                UpdateHotbarUI(); // Panggil efek pop-up UI
            }
            else
            {
                // Log peringatan pembantu di Console agar kamu tahu tombol dikunci
                Debug.Log("<color=yellow><b>[DIKUNCI]</b> Kamu belum mengambil pedang di tanah! Tekan 2 tidak berfungsi.</color>");
            }
        }

        // ==========================================
        // 4. SISTEM SERANGAN / MENGAYUN (TOMBOL R)
        // ==========================================
        if (Input.GetKeyDown(KeyCode.R) && isArmed) // Hanya bisa serang JIKA SEDANG PEGANG SENJATA
        {
            // Memanggil parameter Trigger bernama "Swing" di Animator
            if (anim != null) 
            {
                anim.SetTrigger("Swing");
            }

            // Panggil fungsi serangan untuk melukai musuh
            Attack(); 
        }
    }

    // ==========================================
    // FUNGSI HADIAH TAMBAHAN ATTACK DAMAGE (KILL REWARD)
    // ==========================================
    public void DapatBonusAttack(int bonus)
    {
        attackDamage += bonus; // Meningkatkan kekuatan tebasan secara permanen
        Debug.Log($"<color=green><b>[REWARD ATK]</b> Monster kalah! Attack Damage naik +{bonus}. Total Damage Saat Ini: {attackDamage}</color>");
    }

    void FixedUpdate()
    {
        // Menjalankan pergerakan secara fisik menggunakan Rigidbody2D
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    // ==========================================
    // FUNGSI KHUSUS EFEK POP-UP UI
    // ==========================================
    void UpdateHotbarUI()
    {
        if (slotTanganUI != null && slotSenjataUI != null)
        {
            // Set skala aktif/non-aktif
            slotTanganUI.localScale = new Vector3(!isArmed ? activeScale : normalScale, !isArmed ? activeScale : normalScale, 1f);
            slotSenjataUI.localScale = new Vector3(isArmed ? activeScale : normalScale, isArmed ? activeScale : normalScale, 1f);
            
            // Opsional: Jika ingin mengganti transparansi biar kelihatan mana yang tidak aktif
            slotTanganUI.GetComponent<UnityEngine.UI.Image>().color = !isArmed ? Color.white : new Color(1, 1, 1, 0.5f);
            slotSenjataUI.GetComponent<UnityEngine.UI.Image>().color = isArmed ? Color.white : new Color(1, 1, 1, 0.5f);
        }
    }

    // ==========================================
    // FUNGSI MEMBERIKAN DAMAGE KE MUSUH
    // ==========================================
    void Attack()
    {
        // Cegah error jika Attack Point belum dipasang di Unity
        if (attackPoint == null) return; 

        // 1. Pindahkan posisi Attack Point agar otomatis mengikuti arah hadap karakter (Kanan/Kiri)
        Vector3 pos = attackPoint.localPosition;
        if (hadapKanan) pos.x = Mathf.Abs(pos.x); // Geser titik serang ke kanan
        else pos.x = -Mathf.Abs(pos.x);           // Geser titik serang ke kiri
        attackPoint.localPosition = pos;

        // 2. Deteksi semua musuh dalam lingkaran jangkauan pedang
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        // 3. Berikan damage ke musuh yang terdeteksi
        foreach(Collider2D enemy in hitEnemies)
        {
            // Cari komponen EnemyHealth pada objek yang kena tebas
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                // KIRIM JUGA POSISI PLAYER SEBAGAI PUSAT PENTALAN (transform)
                enemyHealth.TakeDamage(attackDamage, transform);
            }
        }
    }

    // ==========================================
    // FUNGSI VISUAL BANTUAN DI UNITY EDITOR
    // ==========================================
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}