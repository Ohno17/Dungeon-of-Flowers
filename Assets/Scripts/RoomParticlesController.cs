using System.Collections.Generic;
using UnityEngine;

public class RoomParticlesController : MonoBehaviour
{
    [SerializeField] private GameObject defaultParticle;
    [SerializeField] private GameObject activatedParticle;
    [SerializeField] private List<Vector3Int> activatedPlaces;
    [SerializeField] private Color color = Color.purple;

    private bool lastActivated;
    private bool activated = false;

    void Awake()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
    }

    void Start()
    {
        defaultParticle.SetActive(true);
        activatedParticle.SetActive(false);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = color;
        foreach (Vector3Int place in activatedPlaces)
        {
            Gizmos.DrawWireCube(
                place * new Vector3Int(GameUtils.ROOM_WIDTH, GameUtils.ROOM_HEIGHT, 1),
                new Vector3(GameUtils.ROOM_WIDTH, GameUtils.ROOM_HEIGHT, 0)
            );
        }
    }

    void OnDestroy()
    {
        GameManager.ChangeRoomEvent -= ChangeRoom;
    }

    void ChangeRoom(object sender, Vector3Int newPosition)
    {
        lastActivated = activated;
        activated = false;
        foreach (Vector3Int pos in activatedPlaces)
        {
            if (pos == newPosition)
            {
                activated = true;
                break;
            }
        }

        if (lastActivated != activated)
        {
            defaultParticle.SetActive(!activated);
            activatedParticle.SetActive(activated);
        }

        ParticleSystem system = (activated ? activatedParticle : defaultParticle).GetComponent<ParticleSystem>();

        ParticleSystem.ShapeModule shape = system.shape;
        shape.scale = new Vector3(GameUtils.ROOM_WIDTH, GameUtils.ROOM_HEIGHT, 0);
        foreach (var contiguousZone in GameManager.floorInformation.contiguousZones)
        {
            if (contiguousZone.IsWithinBounds(newPosition))
            {
                gameObject.transform.position = GameUtils.ROOM_SIZE * (contiguousZone.max + contiguousZone.min) / 2 + gameObject.transform.position.z * Vector3.forward;
                shape.scale = new Vector3(GameUtils.ROOM_WIDTH * contiguousZone.GetWidth(), GameUtils.ROOM_HEIGHT * contiguousZone.GetHeight(), 0);
                return;
            }
        }
    
        system.Simulate(20, true, false);
        system.Play();

        Vector3Int newRoomPosition = GameUtils.TileRoomPosition(GameObject.FindGameObjectWithTag(GameUtils.PLAYER_TAG).GetComponent<GridMover>().gridPosition);
        gameObject.transform.position = newRoomPosition * GameUtils.ROOM_SIZE + gameObject.transform.position.z * Vector3.forward;
    }
}
