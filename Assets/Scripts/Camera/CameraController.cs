using Unity.VisualScripting;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    Camera camera;

    float cameraSize;

    [SerializeField] float minCameraSize = 3.5f;
    [SerializeField] float maxCameraSize = 10.0f;

    [SerializeField] float scrollSpeed = 0.3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        camera = GetComponent<Camera>();
    }

    void Start()
    {
        cameraSize = 5;
        camera.orthographicSize = cameraSize;
    }

    // Update is called once per frame
    void Update()
    {
        if (InputManager.Instance.ScrollInput == 0) return;

        cameraSize = Mathf.Clamp(cameraSize + InputManager.Instance.ScrollInput * scrollSpeed, minCameraSize, maxCameraSize);

        camera.orthographicSize = cameraSize;
    }
}
