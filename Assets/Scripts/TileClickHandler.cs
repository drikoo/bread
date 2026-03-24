using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class TileClickHandler : MonoBehaviour, IPointerClickHandler
{
    private Tilemap _tilemap;
    public LayerMask CharacterMask;


    void Awake()
    {
        _tilemap = GetComponent<Tilemap>();
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (UIManager.Instance == null) return;

        Vector3 mouseWorldPos = eventData.pointerCurrentRaycast.worldPosition;
        Vector3Int coordinate = _tilemap.WorldToCell(mouseWorldPos);

        Vector3 worldPos = _tilemap.GetCellCenterWorld(coordinate);

        if (_tilemap.HasTile(coordinate))
        {
            Collider2D[] colliders = Physics2D.OverlapBoxAll(worldPos, _tilemap.cellSize * 0.9f, 0f, CharacterMask);
            if (UIManager.Instance.IsAwaitingMoveDestination)
            {
                if (colliders.Length > 0)
                {
                    // Destination occupied; ignore click while choosing move tile.
                    return;
                }

                UIManager.Instance.currentSeletedTilePos = worldPos;
                UIManager.Instance.ConfirmMoveDestination(worldPos);
                return;
            }

            if (colliders.Length > 0)
            {
                UIManager.Instance.currentSelectedChar = colliders[0].GetComponent<Character>();
            }
            else
            {
                UIManager.Instance.currentSeletedTilePos = worldPos;
                UIManager.Instance.deselectCharacter();
            }
        }
    }
}
