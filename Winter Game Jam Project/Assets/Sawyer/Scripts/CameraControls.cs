using UnityEngine;

public class CameraControls : MonoBehaviour
{
    [SerializeField] private GameObject player;
    private Camera cam;
    public GameObject room;
    public LineRenderer roomBorders;
    private Vector2 targetPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        cam = gameObject.GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {


        //pick Target Pos
        targetPos = new Vector2(player.transform.position.x, player.transform.position.y);
        transform.position = new Vector3(targetPos.x, targetPos.y, transform.position.z);
        Vector3[] camCorners = {
        cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0)),
        cam.ViewportToWorldPoint(new Vector3(1f, 1f, 0))
        };
        if (roomBorders.GetPosition(0).x > camCorners[0].x)
        {
            targetPos.x = roomBorders.GetPosition(0).x + cam.orthographicSize * 1 * cam.aspect;
        }
        if (roomBorders.GetPosition(0).y > camCorners[0].y)
        {
            targetPos.y = roomBorders.GetPosition(0).y + cam.orthographicSize;
        }
        if (roomBorders.GetPosition(1).x < camCorners[1].x)
        {
            targetPos.x = roomBorders.GetPosition(1).x - cam.orthographicSize * 1 * cam.aspect;
        }
        if (roomBorders.GetPosition(1).y < camCorners[1].y)
        {
            targetPos.y = roomBorders.GetPosition(1).y - cam.orthographicSize;
        }

        //Move to Pos
        transform.position = new Vector3(targetPos.x, targetPos.y, transform.position.z);
    }
}
