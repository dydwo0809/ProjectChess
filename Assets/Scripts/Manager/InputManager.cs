using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    [SerializeField] Camera camera;

    public Vector3 MousePos {  get; private set; }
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

        if (mouse != null)
        {
            Vector3 ScreenPos = mouse.position.ReadValue();
            MousePos = camera.ScreenToWorldPoint(ScreenPos);
        }
    }
}
