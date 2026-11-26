using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Transform cameratransform;
    [SerializeField] private float sensitivity = 0.03f;
    [SerializeField] private float minpitch = -90f;
    [SerializeField] private float maxpitch = 90f;

    [Header("Crouch Camera")]
    [SerializeField] private float standcameraheight = 3.39f;
    [SerializeField] private float crouchcameraheight = 1.0f;
    [SerializeField] private float crouchcameraspeed = 8f;

    private Vector2 lookinput;
    private float pitch;

    private Movement movement;

    // Update is called once per frame  
    private void Awake()
    {
        movement = GetComponent<Movement>();    
    }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false; 
    }
    void Update()
    {
        Look();
        updatecrouchcamera();
    }
    public void OnLook(InputValue value)
    {
        lookinput = value.Get<Vector2>();
    }
    private void Look()
    {
        transform.Rotate(Vector3.up * lookinput.x * sensitivity);
        pitch -= lookinput.y * sensitivity;
        pitch= Mathf.Clamp(pitch,minpitch, maxpitch);

        cameratransform.localRotation= Quaternion.Euler(pitch,0f,0f);
    }
    private void updatecrouchcamera()
    {
        float targetheight = movement.Iscrouching() ? crouchcameraheight : standcameraheight;
        Vector3 cameraposition = cameratransform.localPosition;
        
        cameraposition.y=Mathf.Lerp(cameraposition.y,targetheight,crouchcameraspeed*Time.deltaTime);
        cameratransform.localPosition = cameraposition;
    }
}
