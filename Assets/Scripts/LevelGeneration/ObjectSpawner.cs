using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject keyPrefab;
    public GameObject lockPrefab;
    public GameObject trapPrefab;

    [Header("Sprites")]
    public Sprite[] keySprites;
    public Sprite[] lockSprites;

    private List<GameObject> spawnedKeys = new List<GameObject>();
    private List<GameObject> spawnedLocks = new List<GameObject>();
    private List<GameObject> spawnedTraps = new List<GameObject>();
    private List<Vector3> usedPositions = new List<Vector3>();

    public void ClearAllObjects()
    {
        // Destroy all spawned objects
        foreach (GameObject obj in spawnedKeys)
            if (obj != null) Destroy(obj);

        foreach (GameObject obj in spawnedLocks)
            if (obj != null) Destroy(obj);

        foreach (GameObject obj in spawnedTraps)
            if (obj != null) Destroy(obj);

        // Clear lists
        spawnedKeys.Clear();
        spawnedLocks.Clear();
        spawnedTraps.Clear();
        usedPositions.Clear();
    }

    public void SpawnObjects(Tilemap groundTilemap, int keyCount, int trapCount)
    {
        if (groundTilemap == null)
        {
            Debug.LogError("Ground tilemap is null! Cannot spawn objects.");
            return;
        }

        Debug.Log($"Spawning {keyCount} keys and {trapCount} traps");

        // Spawn keys and locks
        for (int i = 0; i < keyCount; i++)
        {
            SpawnKeyLockPair(groundTilemap, i);
        }

        // Spawn traps
        for (int i = 0; i < trapCount; i++)
        {
            SpawnTrap(groundTilemap, i);
        }
    }

    private void SpawnKeyLockPair(Tilemap groundTilemap, int index)
    {
        // Spawn key
        Vector3 keyPos = GetRandomGroundPosition(groundTilemap);
        GameObject keyGO = Instantiate(keyPrefab, keyPos, Quaternion.identity);
        keyGO.name = "Key_" + index;
        keyGO.tag = "Key";

        // Set key sprite
        SpriteRenderer keySR = keyGO.GetComponent<SpriteRenderer>();
        if (keySR != null && keySprites != null && keySprites.Length > 0)
        {
            keySR.sprite = keySprites[index % keySprites.Length];
        }

        // Setup key item
        KeyItem keyItem = keyGO.GetComponent<KeyItem>();
        if (keyItem == null) keyItem = keyGO.AddComponent<KeyItem>();
        keyItem.pairIndex = index;

        spawnedKeys.Add(keyGO);
        usedPositions.Add(keyPos);

        // Spawn lock
        Vector3 lockPos = GetRandomGroundPosition(groundTilemap);
        GameObject lockGO = Instantiate(lockPrefab, lockPos, Quaternion.identity);
        lockGO.name = "Lock_" + index;
        lockGO.tag = "Lock";

        // Set lock sprite
        SpriteRenderer lockSR = lockGO.GetComponent<SpriteRenderer>();
        if (lockSR != null && lockSprites != null && lockSprites.Length > 0)
        {
            lockSR.sprite = lockSprites[index % lockSprites.Length];
        }

        // Setup lock item
        LockItem lockItem = lockGO.GetComponent<LockItem>();
        if (lockItem == null) lockItem = lockGO.AddComponent<LockItem>();
        lockItem.pairIndex = index;

        spawnedLocks.Add(lockGO);
        usedPositions.Add(lockPos);
    }

    private void SpawnTrap(Tilemap groundTilemap, int index)
    {
        Vector3 trapPos = GetRandomGroundPosition(groundTilemap);
        GameObject trapGO = Instantiate(trapPrefab, trapPos, Quaternion.identity);
        trapGO.name = "Trap_" + index;
        trapGO.tag = "Damage";
        spawnedTraps.Add(trapGO);
        usedPositions.Add(trapPos);
    }

    public Vector3 GetRandomGroundPosition(Tilemap groundTilemap)
    {
        if (groundTilemap == null)
        {
            Debug.LogError("Ground tilemap is null!");
            return Vector3.zero;
        }

        List<Vector3> positions = new List<Vector3>();
        BoundsInt bounds = groundTilemap.cellBounds;

        // Collect all available ground positions
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, 0);
                if (groundTilemap.GetTile(cellPos) != null)
                {
                    Vector3 worldPos = groundTilemap.GetCellCenterWorld(cellPos);
                    if (!IsPositionUsed(worldPos))
                        positions.Add(worldPos);
                }
            }
        }

        // Fallback if no positions available
        if (positions.Count == 0)
        {
            Debug.LogWarning("No available positions found! Using fallback position.");
            return groundTilemap.GetCellCenterWorld(new Vector3Int(1, 1, 0));
        }

        return positions[Random.Range(0, positions.Count)];
    }

    private bool IsPositionUsed(Vector3 pos)
    {
        foreach (Vector3 usedPos in usedPositions)
        {
            if (Vector3.Distance(pos, usedPos) < 0.5f)
                return true;
        }
        return false;
    }

    public void AddUsedPosition(Vector3 pos)
    {
        usedPositions.Add(pos);
    }

    public void RemoveLockFromList(GameObject lockObj)
    {
        if (lockObj != null && spawnedLocks.Contains(lockObj))
        {
            spawnedLocks.Remove(lockObj);
        }
    }

    private void OnDestroy()
    {
        ClearAllObjects();
    }
}