using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public Camera cam;
    public Transform followTarget;

    private Vector2 startingPosition;
    private float startingZ;
    private Vector2 startCamPosition;
    private float parallaxFactor;

    void Start()
    {
        if (cam == null)
            cam = Camera.main;

        startingPosition = transform.position;
        startingZ = transform.position.z;
        startCamPosition = cam.transform.position;

        // Calculate distance and clip plane to determine parallax scale
        float distanceFromTarget = transform.position.z - followTarget.position.z;
        float clippingPlane = cam.transform.position.z + (distanceFromTarget > 0 ? cam.farClipPlane : cam.nearClipPlane);

        parallaxFactor = Mathf.Abs(distanceFromTarget) / clippingPlane;
    }

    void Update()
    {
        // Calculate how much the camera has moved since game start
        Vector2 camMoveSinceStart = (Vector2)cam.transform.position - startCamPosition;

        // Apply movement scaled by the parallax factor
        Vector2 newPosition = startingPosition + (camMoveSinceStart * parallaxFactor);

        transform.position = new Vector3(newPosition.x, newPosition.y, startingZ);
    }
}