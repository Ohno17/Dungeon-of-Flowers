using System.Collections.Generic;
using UnityEngine;

public class RoomParticlesController : MonoBehaviour
{
    [SerializeField] private GameObject defaultParticle;
    [SerializeField] private GameObject activatedParticle;
    [SerializeField] private List<Vector3Int> activatedPlaces;

    private bool lastActivated;
    private bool activated = false;

    void Start()
    {
        GameManager.ChangeRoomEvent += ChangeRoom;

        defaultParticle.SetActive(true);
        activatedParticle.SetActive(false);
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
        system.Simulate(20, true, false);
        system.Play();

        gameObject.transform.position = newPosition * new Vector3Int(GameUtils.ROOM_WIDTH, GameUtils.ROOM_HEIGHT, 1) + Vector3Int.back * 3;
    }
}
