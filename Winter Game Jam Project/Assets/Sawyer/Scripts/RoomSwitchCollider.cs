using UnityEngine;

public class RoomSwitchCollider : MonoBehaviour
{
    [SerializeField] private GameObject targetRoom;
    [SerializeField] private GameObject player;
    private PlayerRoomControl pRC;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        pRC = player.GetComponent<PlayerRoomControl>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        pRC.SwitchRooms(targetRoom);
    }
}
