using UnityEngine;

public interface ITool
{
    bool Available {get;}
    // Included just to make sure tool knows when it is active
    void OnEnable();
    void OnDisable();
    // Used by manager when using tool
    void Use(Vector3Int direction);
}