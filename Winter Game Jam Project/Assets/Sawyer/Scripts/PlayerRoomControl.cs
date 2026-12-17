using UnityEngine;
using UnityEngine.Rendering;

public class PlayerRoomControl : MonoBehaviour
{
    public GameObject currentRoom;
    private GameObject cam;
    private CameraControls camControls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera");
        camControls = cam.GetComponent<CameraControls>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void SwitchRooms(GameObject room)
    {
        currentRoom = room;
        camControls.room = room;
        camControls.roomBorders = room.GetComponent<LineRenderer>();
    }
}
