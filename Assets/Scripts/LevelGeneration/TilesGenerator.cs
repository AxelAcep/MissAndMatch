using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public class MapGenerator : MonoBehaviour
{
    [Header("Tilemap")]
    public Tilemap tilemap;
    public Tilemap tilemapGround;
    public Tilemap tilemapTop;
    public Tilemap tilemapWall;

    [Header("Map Size")]
    public int width = 10;
    public int height = 10;

    [Header("Corner Tiles")]
    public TileBase bottomLeftTile;
    public TileBase bottomRightTile;
    public TileBase topLeftTile;
    public TileBase topRightTile;

    [Header("Edge Tiles")]
    public TileBase topTile;
    public TileBase bottomTile;
    public TileBase leftTile;
    public TileBase rightTile;

    [Header("Ground Tiles")]
    public TileBase[] groundTiles;

    [Header("Outer Wall")]
    public TileBase[] outerWallTiles;
    public int outerRingCount = 2;

    [Header("Light Settings")]
    public int lightCount = 4;
    public float intensityMin = 0.3f;
    public float intensityMax = 0.6f;
    public float falloff = 0.5f;
    public int maxVertices = 6;

    private List<GameObject> spawnedLights = new List<GameObject>();

    // Awake dihapus, biar GameLoopManager yang kontrol kapan generate

    public void GenerateMap()
    {
        // Clear previous tiles
        if (tilemapGround != null) tilemapGround.ClearAllTiles();
        if (tilemapTop != null) tilemapTop.ClearAllTiles();
        if (tilemapWall != null) tilemapWall.ClearAllTiles();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (x == 0 && y == 0) tilemapWall.SetTile(pos, bottomLeftTile);
                else if (x == width - 1 && y == 0) tilemapWall.SetTile(pos, bottomRightTile);
                else if (x == 0 && y == height - 1) tilemapWall.SetTile(pos, topLeftTile);
                else if (x == width - 1 && y == height - 1) tilemapWall.SetTile(pos, topRightTile);
                else if (y == height - 1) tilemapTop.SetTile(pos, topTile);
                else if (y == 0) tilemapWall.SetTile(pos, bottomTile);
                else if (x == 0) tilemapWall.SetTile(pos, leftTile);
                else if (x == width - 1) tilemapWall.SetTile(pos, rightTile);
                else
                {
                    int rand = Random.Range(0, groundTiles.Length);
                    tilemapGround.SetTile(pos, groundTiles[rand]);
                }
            }
        }

        // Outer wall
        for (int ring = 1; ring <= outerRingCount; ring++)
        {
            for (int x = -ring; x < width + ring; x++)
            {
                for (int y = -ring; y < height + ring; y++)
                {
                    if (x < 0 || x >= width || y < 0 || y >= height)
                    {
                        Vector3Int pos = new Vector3Int(x, y, 0);
                        int rand = Random.Range(0, outerWallTiles.Length);
                        tilemapWall.SetTile(pos, outerWallTiles[rand]);
                    }
                }
            }
        }
    }

    public void GenerateLights()
    {
        // Clear previous lights
        foreach (GameObject light in spawnedLights)
        {
            if (light != null) Destroy(light);
        }
        spawnedLights.Clear();

        if (tilemapGround == null) return;

        BoundsInt bounds = tilemapGround.cellBounds;
        List<Vector3> groundPositions = new List<Vector3>();
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, 0);
                if (tilemapGround.GetTile(cellPos) != null)
                    groundPositions.Add(tilemapGround.GetCellCenterWorld(cellPos));
            }
        }

        for (int i = 0; i < lightCount; i++)
        {
            if (groundPositions.Count == 0) break;

            Vector3 centerPos = groundPositions[Random.Range(0, groundPositions.Count)];

            GameObject lightGO = new GameObject("FreeFormLight_" + i);
            lightGO.transform.position = centerPos;

            Light2D light2D = lightGO.AddComponent<Light2D>();
            light2D.lightType = Light2D.LightType.Point;
            light2D.intensity = Random.Range(intensityMin, intensityMax);
            light2D.pointLightInnerRadius = 0.5f;
            light2D.pointLightOuterRadius = Random.Range(1f, 2f);
            light2D.pointLightOuterAngle = 360f;

            spawnedLights.Add(lightGO);
        }
    }
}