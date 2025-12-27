using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Level Settings")]
    public int currentLevel = 1;
    public int baseWidth = 10;
    public int baseHeight = 10;
    public int baseKeyCount = 3;
    public int baseTrapCount = 2;
    public float baseTime = 60f;

    private int remainingLocks;

    public int GetMapWidth() => baseWidth + (currentLevel - 1);
    public int GetMapHeight() => baseHeight + (currentLevel - 1);
    public int GetKeyCount() => baseKeyCount + (currentLevel - 1);
    public int GetTrapCount() => baseTrapCount + (currentLevel - 1);

    public float GetLevelTime()
    {
        float time = baseTime - (currentLevel - 1) * 5f;
        return Mathf.Max(time, 15f); // Minimum 15 seconds
    }

    public void InitializeLevel(int level)
    {
        currentLevel = level;
        remainingLocks = GetKeyCount();
        Debug.Log($"Level {currentLevel} initialized - Keys: {remainingLocks}");
    }

    public void OnLockOpened()
    {
        remainingLocks--;
        Debug.Log($"Lock opened! Remaining: {remainingLocks}");
    }

    public bool IsLevelComplete()
    {
        return remainingLocks <= 0;
    }

    public void NextLevel()
    {
        currentLevel++;
        Debug.Log($"Advancing to level {currentLevel}");
    }

    public void ResetToLevel(int level)
    {
        currentLevel = level;
        remainingLocks = 0;
    }

    public int GetRemainingLocks() => remainingLocks;
}