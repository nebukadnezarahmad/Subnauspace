using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target; // Kolom Player

    [Header("Kecepatan Kamera")]
    public float smoothing = 5f; 

    [Header("Kunci Tinggi Kamera (Y Axis)")]
    public bool lockY = true; // Centang ini agar kamera tidak naik/turun
    public float fixedYPosition = 3.5f; // Ketik di sini mau setinggi apa kameranya

    [Header("Offset Manual (Jika Lock Y Dimatikan)")]
    public Vector2 offset = new Vector2(0f, 2f); 

    // ======================================================================
    // --- TAMBAHAN KODE BARU: BATAS AGAR KAMERA TIDAK KELUAR MAP ---
    // ======================================================================
    [Header("Batas Kanan & Kiri Kamera")]
    [Tooltip("Kamera akan berhenti bergerak ke kiri jika melewati angka ini")]
    public float minX = -15f; 
    
    [Tooltip("Kamera akan berhenti bergerak ke kanan jika melewati angka ini")]
    public float maxX = 15f;  

    void FixedUpdate()
    {
        if (target != null)
        {
            // Kamera akan selalu mengikuti koordinat X Player
            float targetX = target.position.x + offset.x;

            // --- PROSES MENGUNCI KOORDINAT X (CLAMP) ---
            // Baris ini memaksa targetX agar nilainya terkunci di antara minX dan maxX
            targetX = Mathf.Clamp(targetX, minX, maxX);

            // Jika lockY aktif, kamera pakai nilai fixedYPosition (tidak akan amblas)
            float targetY = lockY ? fixedYPosition : target.position.y + offset.y;

            // Sumbu Z wajib -10f untuk kamera 2D
            Vector3 targetPosition = new Vector3(targetX, targetY, -10f);
            
            // Gerakan mengejar yang mulus
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothing * Time.deltaTime);
        }
    }
}