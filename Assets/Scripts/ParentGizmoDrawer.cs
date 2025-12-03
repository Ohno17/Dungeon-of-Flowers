using UnityEngine;

public class ParentGizmoDrawer : MonoBehaviour
{
    [SerializeField] private Color color = Color.yellow;
    void OnDrawGizmos()
    {
        Gizmos.color = color;
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            Gizmos.DrawWireSphere(gameObject.transform.GetChild(i).position, 1);
        }
        
    }
}