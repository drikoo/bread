using UnityEngine;
using UnityEngine.Tilemaps;

public enum HoverState
{
    Default,
    Move,
    Forbidden
}


public class TileHoverEffect : MonoBehaviour
{
    //重构---------------
    public Tilemap highlightTilemap; // 拖入你的 HoverHighlight 图层
    public Tilemap groundTilemap; // 用于判断鼠标是否在可走地块上
    private TileBase highlightTile;    
    public TileBase defaultHighlightTile;    
    public TileBase moveHighlightTile;

    public TileBase forbiddenHighlightTile;   

    public Grid grid;                // 场景中的 Grid
    public LayerMask characterMask;
    [Range(0.1f, 1f)] public float occupiedCheckScale = 0.9f;

    private Vector3Int lastCellPos;  // 记录上一次高亮的坐标

    void Update()
    {
        // 1. 获取鼠标在世界空间的位置
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        
        // 2. 将世界位置转换为网格坐标 (Cell Position)
        Vector3Int currentCellPos = grid.WorldToCell(new Vector3(mouseWorldPos.x, mouseWorldPos.y, 0));

        // 3. 性能优化：只有当鼠标移入新格子时才更新
        if (currentCellPos != lastCellPos)
        {
            UpdateHoverState(currentCellPos);

            // 清除旧格子的 Tile
            highlightTilemap.SetTile(lastCellPos, null);
            
            // 在新格子放置 Tile
            highlightTilemap.SetTile(currentCellPos, highlightTile);
            
            // 更新记录
            lastCellPos = currentCellPos;
        }
    }

    void Start()
    {
        setHoverState(HoverState.Default);
    }

    public void setHoverState(HoverState state)
    {
        switch (state)
        {
            case HoverState.Default:
                highlightTile = defaultHighlightTile;
                break;
            case HoverState.Move:
                highlightTile = moveHighlightTile;
                break;
            case HoverState.Forbidden:
                highlightTile = forbiddenHighlightTile;
                break;
        }
    }

    private void UpdateHoverState(Vector3Int cellPos)
    {
        if (UIManager.Instance != null && UIManager.Instance.IsAwaitingMoveDestination)
        {
            bool reachable = IsReachableMoveDestination(cellPos);
            setHoverState(reachable ? HoverState.Move : HoverState.Forbidden);
            return;
        }

        setHoverState(HoverState.Default);
    }

    private bool IsReachableMoveDestination(Vector3Int cellPos)
    {
        Tilemap checkTilemap = groundTilemap != null ? groundTilemap : highlightTilemap;
        if (checkTilemap == null) return true;

        if (groundTilemap != null && !groundTilemap.HasTile(cellPos))
        {
            return false;
        }

        if (characterMask.value == 0)
        {
            return true;
        }

        Vector3 worldPos = checkTilemap.GetCellCenterWorld(cellPos);
        Vector2 size = checkTilemap.cellSize * Mathf.Clamp01(occupiedCheckScale);
        Collider2D hit = Physics2D.OverlapBox(worldPos, size, 0f, characterMask);
        return hit == null;
    }
}
