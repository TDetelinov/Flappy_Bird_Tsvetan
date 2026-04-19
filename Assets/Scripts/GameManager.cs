using UnityEngine;
using TMPro; // Importante para usar TextMeshPro
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Elements")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreTextHUD;      // Texto que se ve mientras juegas
    public TextMeshProUGUI finalScoreText;    // Texto de puntos en el Game Over
    public TextMeshProUGUI highScoreText;     // Texto de récord en el Game Over
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip pointSound;

    private int score = 0;
    

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    public void IncreaseScore()
    {
        score++;
        UpdateScoreUI();
        PlaySound(pointSound);
    }

    void UpdateScoreUI()
    {
        scoreTextHUD.text = score.ToString();
    }
    
    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    public void ShowGameOver()
    {
        // 1. Detener el tiempo
        Time.timeScale = 0f;

        // 2. Gestionar el récord (High Score)
        int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > savedHighScore)
        {
            savedHighScore = score;
            PlayerPrefs.SetInt("HighScore", savedHighScore);
        }

        // 3. Asignar textos al panel
        finalScoreText.text = "POINTS: " + score.ToString();
        highScoreText.text = "RECORD: " + savedHighScore.ToString();

        // 4. Mostrar panel y ocultar HUD
        scoreTextHUD.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}