using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(LineRenderer))]
public class TilemapTileOutlineFixed : MonoBehaviour
{
    [Header("Tilemap Settings")]
    public Tilemap groundTilemap;

    [Header("Line Settings")]
    public Color lineColor = Color.green;
    [Range(0.01f, 0.5f)] public float lineWidth = 0.05f;

    private GameObject outlinesContainer;

    void Start()
    {
        if (groundTilemap == null)
        {
            Debug.LogWarning("Tilemap Ground belum diassign!");
            return;
        }

        // Buat container untuk organize hierarchy
        outlinesContainer = new GameObject("TileOutlines_Container");
        outlinesContainer.transform.SetParent(transform, false);

        DrawTileOutlines();
    }

    // Method baru untuk regenerate outlines
    public void RegenerateOutlines()
    {
        // Clear old outlines
        ClearOutlines();

        // Create new container if needed
        if (outlinesContainer == null)
        {
            outlinesContainer = new GameObject("TileOutlines_Container");
            outlinesContainer.transform.SetParent(transform, false);
        }

        // Draw new outlines
        DrawTileOutlines();
    }

    void ClearOutlines()
    {
        // Destroy previous outlines container and all children
        if (outlinesContainer != null)
        {
            Destroy(outlinesContainer);
            outlinesContainer = null;
        }
    }

    void DrawTileOutlines()
    {
        if (groundTilemap == null) return;

        BoundsInt bounds = groundTilemap.cellBounds;

        // Loop semua tile
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, 0);
                TileBase tile = groundTilemap.GetTile(cellPos);
                if (tile != null)
                    DrawOutline(cellPos);
            }
        }

        Debug.Log("Tile outlines regenerated for bounds: " + bounds);
    }

    void DrawOutline(Vector3Int cellPos)
    {
        Vector3 bottomLeft = groundTilemap.CellToWorld(cellPos);
        Vector3 bottomRight = bottomLeft + Vector3.right;
        Vector3 topLeft = bottomLeft + Vector3.up;
        Vector3 topRight = bottomLeft + Vector3.up + Vector3.right;

        GameObject lineGO = new GameObject("TileOutline_" + cellPos.x + "_" + cellPos.y);
        lineGO.transform.SetParent(outlinesContainer.transform, false);

        LineRenderer lr = lineGO.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.loop = true;
        lr.positionCount = 5;
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;

        // Sorting layer settings
        lr.sortingLayerName = "Danger"; // Sesuaikan dengan sorting layer kamu
        lr.sortingOrder = 100;

        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = lineColor;
        lr.material = mat;

        lr.SetPosition(0, bottomLeft);
        lr.SetPosition(1, topLeft);
        lr.SetPosition(2, topRight);
        lr.SetPosition(3, bottomRight);
        lr.SetPosition(4, bottomLeft);
    }
}