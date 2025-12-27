using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

public class GameLoopManager : MonoBehaviour
{
    [Header("References")]
    public GameObject player;
    public MapGenerator mapGenerator;
    public TilemapTileOutlineFixed tileOutline;

    [Header("Managers")]
    public LevelManager levelManager;
    public UIManager uiManager;
    public ObjectSpawner objectSpawner;

    private float levelTime;
    private int currentScore;
    private bool isGameOver = false;
    private bool isPaused = false;

    private const int LEVEL_COMPLETE_BASE_SCORE = 100;

    void Start()
    {
        Debug.Log("=== GameLoopManager Start ===");

        // Force reset time scale
        Time.timeScale = 1f;

        // Setup UI
        if (uiManager != null)
        {
            uiManager.SetupRetryButton(RestartGame);
        }

        // Setup audio
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameLoopBGM();
        }

        // Start first level
        StartLevel(levelManager.currentLevel);
    }

    void Update()
    {
        HandlePauseInput();

        if (isGameOver || isPaused) return;

        UpdateTimer();
        CheckPlayerHealth();
    }

    private void HandlePauseInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isGameOver) return;

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    private void UpdateTimer()
    {
        if (levelTime > 0)
        {
            levelTime -= Time.deltaTime;
            if (uiManager != null)
                uiManager.UpdateTime(levelTime);
        }
        else
        {
            GameOver();
        }
    }

    private void CheckPlayerHealth()
    {
        if (player != null)
        {
            PlayerMovement2D pm = player.GetComponent<PlayerMovement2D>();
            if (pm != null && pm.currentHP <= 0)
            {
                GameOver();
            }
        }
    }

    void StartLevel(int level)
    {
        Debug.Log($"=== Starting Level {level} ===");

        // Reset game state
        isGameOver = false;
        isPaused = false;
        Time.timeScale = 1f;

        // Initialize level
        if (levelManager != null)
        {
            levelManager.InitializeLevel(level);
        }

        // Clear previous objects
        if (objectSpawner != null)
        {
            objectSpawner.ClearAllObjects();
        }

        // Generate map
        GenerateMap();

        // Setup player
        SetupPlayer();

        // Spawn objects
        if (objectSpawner != null && mapGenerator != null)
        {
            objectSpawner.SpawnObjects(
                mapGenerator.tilemapGround,
                levelManager.GetKeyCount(),
                levelManager.GetTrapCount()
            );
        }

        // Setup level time
        levelTime = levelManager.GetLevelTime();

        // Update UI
        if (uiManager != null)
        {
            uiManager.UpdateLevel(levelManager.currentLevel);
            uiManager.UpdateScore(currentScore);
            uiManager.UpdateTime(levelTime);
        }

        Debug.Log($"Level {level} started - Map: {levelManager.GetMapWidth()}x{levelManager.GetMapHeight()}");
    }

    private void GenerateMap()
    {
        if (mapGenerator != null)
        {
            mapGenerator.width = levelManager.GetMapWidth();
            mapGenerator.height = levelManager.GetMapHeight();

            // Clear previous tiles
            if (mapGenerator.tilemapGround != null) mapGenerator.tilemapGround.ClearAllTiles();
            if (mapGenerator.tilemapTop != null) mapGenerator.tilemapTop.ClearAllTiles();
            if (mapGenerator.tilemapWall != null) mapGenerator.tilemapWall.ClearAllTiles();

            // Generate new map
            mapGenerator.GenerateMap();
            mapGenerator.GenerateLights();

            // Generate outlines
            if (tileOutline != null)
            {
                tileOutline.RegenerateOutlines();
            }
        }
    }

    private void SetupPlayer()
    {
        if (player != null)
        {
            PlayerMovement2D pm = player.GetComponent<PlayerMovement2D>();
            if (pm != null)
            {
                pm.currentHP = pm.maxHP;
                pm.hasKey = false;
                pm.heldKeyIndex = -1;
                pm.UpdateHearts();
            }

            // Position player
            if (objectSpawner != null && mapGenerator != null)
            {
                Vector3 playerPos = objectSpawner.GetRandomGroundPosition(mapGenerator.tilemapGround);
                playerPos.y = Mathf.Floor(playerPos.y) + 0.5f;
                player.transform.position = playerPos;
                objectSpawner.AddUsedPosition(playerPos);
            }
        }
    }

    public void OnLockOpened(GameObject lockObj)
    {
        Debug.Log("=== OnLockOpened CALLED ===");

        // Remove from spawner list
        if (objectSpawner != null)
        {
            objectSpawner.RemoveLockFromList(lockObj);
        }

        // Update level manager
        if (levelManager != null)
        {
            levelManager.OnLockOpened();

            // Check if level complete
            if (levelManager.IsLevelComplete())
            {
                Debug.Log("=== ALL LOCKS OPENED! NEXT LEVEL! ===");

                // Add score
                int timeBonus = Mathf.CeilToInt(levelTime);
                AddScore(LEVEL_COMPLETE_BASE_SCORE + timeBonus);

                // Next level
                levelManager.NextLevel();
                Invoke(nameof(StartNextLevel), 0.5f);
            }
        }
    }

    void StartNextLevel()
    {
        StartLevel(levelManager.currentLevel);
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        if (uiManager != null)
            uiManager.UpdateScore(currentScore);
    }

    public void GameOver()
    {
        if (isGameOver) return;

        Debug.Log($"=== GAME OVER === Level: {levelManager.currentLevel}, Score: {currentScore}");

        isGameOver = true;
        Time.timeScale = 0f;

        if (uiManager != null)
        {
            uiManager.ShowGameOverUI(levelManager.currentLevel, currentScore);
        }
    }

    public void RestartGame()
    {
        Debug.Log("=== RESTART GAME ===");

        Time.timeScale = 1f;

        if (uiManager != null)
        {
            uiManager.HideGameOverUI();
            uiManager.HidePauseUI();
        }

        currentScore = 0;
        isGameOver = false;
        isPaused = false;

        if (levelManager != null)
        {
            levelManager.ResetToLevel(1);
        }

        CancelInvoke();
        StartLevel(1);
    }

    public void PauseGame()
    {
        Debug.Log("=== GAME PAUSED ===");
        isPaused = true;
        Time.timeScale = 0f;

        if (uiManager != null)
            uiManager.ShowPauseUI();
    }

    public void ResumeGame()
    {
        Debug.Log("=== GAME RESUMED ===");
        isPaused = false;
        Time.timeScale = 1f;

        if (uiManager != null)
            uiManager.HidePauseUI();
    }

    public void ReturnMainMenu()
    {
        Debug.Log("=== RETURNING TO MAIN MENU ===");

        Time.timeScale = 1f;
        isGameOver = false;
        isPaused = false;

        CancelInvoke();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBGM();
        }

        if (objectSpawner != null)
        {
            objectSpawner.ClearAllObjects();
        }

        currentScore = 0;

        if (levelManager != null)
        {
            levelManager.ResetToLevel(1);
        }

        SceneManager.LoadScene("MainMenuScene");
    }

    private void OnDestroy()
    {
        Debug.Log("=== GameLoopManager OnDestroy ===");

        Time.timeScale = 1f;

        if (uiManager != null)
        {
            uiManager.ClearRetryButton();
        }

        CancelInvoke();
    }
}