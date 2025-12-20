using UnityEngine;

public class PlayerSpawnPosition : MonoBehaviour
{
    public Vector3Int enterPosition;
    public Vector3Int returnPosition;
    [SerializeField] private Grid grid;
    [SerializeField] private Color color = Color.blanchedAlmond;

    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(grid.GetCellCenterWorld(enterPosition), 1);
        Gizmos.DrawWireSphere(grid.GetCellCenterWorld(returnPosition), 1);
    }
}
