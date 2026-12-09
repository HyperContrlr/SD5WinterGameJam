using UnityEngine;

public class CameraAnimationCheck : MonoBehaviour
{
    [SerializeField] private Camera mainCam;
    [SerializeField] private Collider targetCollider;
    [SerializeField] private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetCollider = GetComponent<Collider>();
        if (mainCam == null)
        {
            mainCam = Camera.main;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (IsObjectInCameraView(mainCam, targetCollider) && animator.isActiveAndEnabled == false)
        {
            animator.enabled = true;
        }
        else if (!IsObjectInCameraView(mainCam, targetCollider) && animator.isActiveAndEnabled == true)
        {
            animator.enabled = false;
        }
    }
    bool IsObjectInCameraView(Camera cam, Collider col)
    {
        // 1. Calculate the 6 planes that make up the camera's view frustum
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);

        // 2. Test if the object's bounding box intersects with those planes
        return GeometryUtility.TestPlanesAABB(planes, col.bounds);
    }
}
