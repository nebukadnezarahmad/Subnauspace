using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryManager : MonoBehaviour
{
    private bool isTamat = false;

    void Update()
    {
        // Jika sudah tamat dan player menekan tombol Space, ulangi game dari awal
        if (isTamat && Input.GetKeyDown(KeyCode.Space))
        {
            Time.timeScale = 1f; // Kembalikan waktu normal
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void SetupVictory()
    {
        isTamat = true;
        gameObject.SetActive(true); // Memunculkan UI Canvas Gambar Tamat kamu
        Time.timeScale = 0f;        // Hentikan permainan sepenuhnya
    }
}