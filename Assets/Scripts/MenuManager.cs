using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        // Carga la escena del juego. Asegúrate de que el tiempo corra normal.
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game"); 
    }
    
    public void QuitGame()
    {
        Debug.Log("Sortint del joc...");
        Application.Quit(); 
    }
}