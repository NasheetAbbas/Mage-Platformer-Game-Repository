using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Properties")]    
    public float smoothspeed = 0.02f;
    public Vector3 offset;

    [Header("Imports")]
    public Transform target;

    void Start()
    {

    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desiredpostion = target.position + offset;
        Vector3 smoothedpostion = Vector3.Lerp(transform.position, desiredpostion, smoothspeed);
        transform.position = smoothedpostion;
    }
}
