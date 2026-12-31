using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    [SerializeField] Camera camera;

    public Vector3 MousePos {  get; private set; }

    public bool IsMouseDown { get; private set; }
    public bool IsMouseUp { get; private set; }
    public bool IsMousePressed { get; private set; }
    public float ScrollInput {  get; private set; }

    //public LayerMask BoardMask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        camera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null) return;

        IsMouseDown = mouse.leftButton.wasPressedThisFrame;
        IsMouseUp = mouse.leftButton.wasReleasedThisFrame;
        IsMousePressed = mouse.leftButton.isPressed;

        ScrollInput = mouse.scroll.ReadValue().y;

        Vector3 screenPos = mouse.position.ReadValue();
        screenPos.z = -camera.transform.position.z;
        MousePos = camera.ScreenToWorldPoint(screenPos);
    }
}
