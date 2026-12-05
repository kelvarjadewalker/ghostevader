using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public bool IsPaused { get; private set; }
    
    // Public Properties
    public int CurrentScore { get; private set; } 
    public int HighScore { get; private set; } 
    public int NumberOfLives { get; private set; } 
    
    // Editor Fields
    [Header("Game")] 
    [SerializeField] private int numberOfLives = 3;
    [SerializeField] private float timeBetweenRounds = 3;
    [SerializeField] private UIManager uiManager;
    
    [Header("Player")]
    [SerializeField] private Player playerPrefab;

    [Header("Spawners")] 
    [SerializeField] private ObjectSpawner enemySpawnerScript;
    [SerializeField] private ObjectSpawner pickupSpawnerScript;


    // Internal Fields
    private Player _playerScript;


    // Unity Events
    private void Start()
    {
        StartGame();
    }
    
    // Internal Functions
    private void GameOver()
    {
        uiManager.DisplayGameOverPanel(true);
    }

    private void StartGame()
    {
        // Add any startup code
        HighScore = SaveSystem.LoadHighScore();
        IsPaused = false;
        Time.timeScale = 1.0f;
        CurrentScore = 0;
        NumberOfLives = numberOfLives;
        uiManager.SetLivesText(NumberOfLives);
        uiManager.SetScoreText(CurrentScore);
        uiManager.SetHighScoreText(HighScore);
        uiManager.DisplayGameOverPanel(false);
        uiManager.DisplayPauseGamePanel(false);
        StartRound();
    }

    private void StartRound()
    {
        _playerScript = Instantiate(playerPrefab, Vector2.zero, Quaternion.identity);
        enemySpawnerScript.StartSpawner();
        pickupSpawnerScript.StartSpawner();
    }
    
    // Internal Functions
    private IEnumerator DelayedStartRound()
    {
        yield return new WaitForSeconds(timeBetweenRounds);
        StartRound();
    }

    
    // External Functions
    public void IncrementScore(int points)
    {
        CurrentScore += points;
        uiManager.SetScoreText(CurrentScore);

        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
            SaveSystem.SaveHighScore(HighScore);
            uiManager.SetHighScoreText(HighScore);
        }
    }
    
    
    public void PlayerHasDied()
    {
        enemySpawnerScript.StopSpawner();
        pickupSpawnerScript.StopSpawner();
        NumberOfLives--;
        uiManager.SetLivesText(NumberOfLives);

        if (NumberOfLives > 0)
        {
            StartCoroutine(DelayedStartRound());
        }
        else
        {
            GameOver();
        }

    }

    public void TogglePause()
    {
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;
        
        uiManager.DisplayPauseGamePanel(IsPaused);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    public void ResetScore()
    {
        CurrentScore = 0;
    }

    public void RestartGame()
    {
        var sceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(sceneName);
    }

    public void ResetHighScore()
    {
        HighScore = 0;
        SaveSystem.DeleteHighScore();
    }

    

}
