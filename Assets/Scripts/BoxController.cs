using UnityEngine;
using UnityEngine.Tilemaps;

public class BoxController : PushableController
{
    public delegate void AfterMoveEventHandler(object sender, Vector3Int newPosition);
    public static event AfterMoveEventHandler AfterMoveEvent;

    public static float SPREAD_TIME = 1;

    [Header("Box Fields")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool flammable = true;
    [SerializeField] private GameObject meltingParticleEffect;
    [SerializeField] private GameObject fireParticleEffect;
    [SerializeField] private ParticleSystem fireParticleSystem;
    private TilesScriptableObject tilesInformation;
    private bool burning = false;
    private float burningTimer = 0;

    override protected void Awake()
    {
        base.Awake();

        GameManager.ChangeRoomEvent += ChangeRoom;
        GameManager.ChangeLevelEvent += ChangeTilemap;
    }

    void Start()
    {
        fireParticleSystem.Clear();
        fireParticleSystem.Stop();

        tilesInformation = GameManager.floorInformation.tileInformation;
    }

    void Update()
    {
        if (burning && flammable)
        {
            burningTimer += Time.deltaTime;
            if (burningTimer >= SPREAD_TIME)
            {
                burningTimer = 0;
                foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(GameUtils.PUSHABLE_TAG))
                {
                    BoxController box = gameObject.GetComponent<BoxController>();
                    if (box == null) continue;

                    if ((box.mover.gridPosition - mover.gridPosition).magnitude <= 1)
                    {
                        box.SetBurning(true);
                    }
                }

                TryMeltIce(Vector3Int.up);
                TryMeltIce(Vector3Int.down);
                TryMeltIce(Vector3Int.left);
                TryMeltIce(Vector3Int.right);
            }
        }
    }

    override protected void OnDestroy()
    {
        base.OnDestroy();

        GameManager.ChangeRoomEvent -= ChangeRoom;
        GameManager.ChangeLevelEvent -= ChangeTilemap;
    }

    void ChangeRoom(object sender, Vector3Int newRoomPosition)
    {
        if (!gameObject.activeSelf) return;
        if (GameUtils.TileRoomPosition(mover.gridPosition) != newRoomPosition) BoxManager.ReleaseBox(gameObject);

        fireParticleSystem.Clear();
        fireParticleSystem.Stop();
    }

    void ChangeTilemap(string oldLevel)
    {
        if (!gameObject.activeSelf) return;
        BoxManager.ReleaseBox(gameObject);
    }

    override protected void PuzzleReset(object sender)
    {
        if (flammable) SetBurning(false);
        base.PuzzleReset(sender);
    }

    void TryMeltIce(Vector3Int direction)
    {
        Vector3Int tilePosition = mover.gridPosition + direction;
        Tile tile = (Tile)GameManager.currentTilemap.GetTile(tilePosition);
        if (tile == tilesInformation.meltableTile)
        {
            Instantiate(meltingParticleEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(tilePosition) + Vector3.back * 3, Quaternion.identity);
            GameManager.currentTilemap.SetTile(tilePosition, tilesInformation.meltedType);
            SaveManager.currentSaveData.SetOverrideTile(tilePosition, tilesInformation.meltedType);
        }
    }

    public void SetBurning(bool burning)
    {
        if (!flammable) return;

        if (!this.burning && burning)
            Instantiate(fireParticleEffect, GameManager.currentTilemap.layoutGrid.GetCellCenterWorld(mover.gridPosition) + Vector3.back * 3, Quaternion.identity);
        
        this.burning = burning;
        spriteRenderer.material.SetFloat("_Intensity", burning ? 1 : 0);
        if (burning) fireParticleSystem.Play();
        else
        {
            fireParticleSystem.Clear();
            fireParticleSystem.Stop();
        }
    }
    
    override public bool TryMove(Vector3Int direction)
    {
        bool moved = base.TryMove(direction);
        if (moved) AfterMoveEvent?.Invoke(this, mover.gridPosition);
        return moved;
    }
}
