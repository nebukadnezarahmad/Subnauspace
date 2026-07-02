using UnityEngine;
using UnityEngine.SceneManagement; 

public class GameOverManager : MonoBehaviour
{
    private bool isGameOver = false;

    void Update()
    {
        // Jika sudah mati dan menekan tombol Space, reset game
        if (isGameOver && Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
        }
    }

    public void SetupGameOver()
    {
        isGameOver = true;
        gameObject.SetActive(true); // Memunculkan UI Canvas Game Over
        Time.timeScale = 0f;        // Menghentikan waktu/pergerakan game (Pause)
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;        // Kembalikan waktu ke normal sebelum reload scene
        
        // Memuat ulang scene yang sedang aktif dari awal
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}