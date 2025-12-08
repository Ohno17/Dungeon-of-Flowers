using System.Collections.Generic;
using UnityEngine;

public class RoomParticlesController : MonoBehaviour
{
    [SerializeField] private GameObject defaultParticle;
    [SerializeField] private GameObject activatedParticle;
    [SerializeField] private List<Vector3Int> activatedPlaces;

    private bool activated = false;

    void Start()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;
        ChangeRoom(null, Vector3Int.zero);
    }

    void ChangeRoom(object sender, Vector3Int newPosition)
    {
        Debug.Log(newPosition);

        activated = false;
        foreach (Vector3Int pos in activatedPlaces)
        {
            if (pos == newPosition)
            {
                activated = true;
                break;
            }
        }

        defaultParticle.SetActive(!activated);
        activatedParticle.SetActive(activated);

        ParticleSystem system = (activated ? activatedParticle : defaultParticle).GetComponent<ParticleSystem>();
        system.Simulate(20, true, false);
        system.Play();

        gameObject.transform.position = newPosition * new Vector3Int(GameUtils.ROOM_WIDTH, GameUtils.ROOM_HEIGHT, 1) + Vector3Int.back * 3;
    }
}
