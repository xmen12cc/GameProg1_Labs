using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform toFollow;
    [SerializeField] float smoothTime = 3f;
    Vector3 velocity;
    float y, z;

    private void Start()
    {
        y = transform.position.y;
        z = transform.position.z;
        velocity = new Vector3(0, y, z);
    }

    void LateUpdate()
    {
        Vector3 target = new Vector3(toFollow.position.x, y, z);
        transform.position = Vector3.SmoothDamp(
            transform.position, target, ref velocity, smoothTime
        );
    }
}