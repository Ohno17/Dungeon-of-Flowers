using UnityEngine;

public class DangerZoneController : MonoBehaviour
{
    [SerializeField] private Renderer render;
    private Vector3IntZone zone;
    private float timeCreated = 0;
    private float timeToFinish = 0;

    void Start()
    {
        timeCreated = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        float progress = (Time.time - timeCreated) / timeToFinish;
        float clampedProgress = Mathf.Clamp01(progress);
        render.material.SetFloat("_TilingX", transform.localScale.x);
        render.material.SetFloat("_TilingY", transform.localScale.y);
        render.material.SetFloat("_Alpha", 1 - clampedProgress);

        if (progress > 1f) Destroy(gameObject);
    }

    public void SetData(Vector3IntZone zone, float timeToFinish)
    {
        this.zone = zone;
        this.timeToFinish = timeToFinish;

        transform.position = zone.GetWorldCenterPoint(GameManager.currentTilemap) + Vector3.back * 3;
        transform.localScale = new(zone.max.x - zone.min.x, zone.max.y - zone.min.y, 1);
    }
}
