using System;
using UnityEngine;

public class GridMover : MonoBehaviour
{
    [HideInInspector] public Vector3Int gridPosition;
    [HideInInspector] public Vector3Int initalPosition;
    [HideInInspector] public Vector3 worldOffset = Vector3.zero;
    
    [SerializeField] private float lerpSpeed = 15f;
    [SerializeField] private Vector3 offset;
    [SerializeField] private GameObject bigMoveEffect;
    private Vector3 targetWorldPosition;
    private Grid grid;

    void Awake()
    {
        if (GameManager.currentTilemap != null)
        {
            ChangeTilemap("");
        }

        GameManager.ChangeLevelEvent += ChangeTilemap;
    }

    void Update()
    {
        if (GameManager.state == GameManager.GameState.PAUSE) return;
        
        transform.position = Vector3.Lerp(transform.position - worldOffset, targetWorldPosition, lerpSpeed * Time.deltaTime) + worldOffset;
    }

    void OnDestroy()
    {
        GameManager.ChangeLevelEvent -= ChangeTilemap;
    }

    void ChangeTilemap(string oldLevel)
    {
        grid = GameManager.currentTilemap.layoutGrid;
        SetPositionAtomic(grid.WorldToCell(transform.position));
        initalPosition = gridPosition;
    }

    public void Move(Vector3Int direction)
    {
        gridPosition += direction;
        targetWorldPosition = grid.GetCellCenterWorld(gridPosition) + offset;

        if (bigMoveEffect != null && direction.sqrMagnitude >= 2)
        {
            Instantiate(bigMoveEffect, gameObject.transform.position + (direction / 2) + Vector3.back * 3, Quaternion.Euler(0, 0, 90 + Mathf.Rad2Deg * Mathf.Atan2(direction.y, direction.x)));
        }
    }

    public void SetPosition(Vector3Int position)
    {
        gridPosition = position;
        targetWorldPosition = grid.GetCellCenterWorld(position) + offset;
    }

    public void SetPositionAtomic(Vector3Int position)
    {
        if (grid == null)  grid = GameManager.currentTilemap.layoutGrid; // At least try

        gridPosition = position;
        targetWorldPosition = grid.GetCellCenterWorld(position) + offset;
        transform.position = targetWorldPosition;
    }

    public void ResetPosition()
    {
        SetPositionAtomic(initalPosition);
    }
}
