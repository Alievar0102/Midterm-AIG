using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float lookHeight = 1f;
    public float smoothTime = 0.1f;

    [Header("Distance")]
    public float distance = 14f;
    public float minDistance = 6f;
    public float maxDistance = 25f;
    public float zoomSpeed = 8f;

    [Header("Rotation")]
    public float yaw = 0f;
    public float pitch = 50f;
    public float minPitch = 20f;
    public float maxPitch = 80f;
    public float mouseSensitivity = 3f;
    public bool holdRightMouseToRotate = false;

    [Header("Cursor")]
    public bool lockCursor = true;

    private Vector3 focusPoint;
    private Vector3 velocity;

    void Start()
    {
        if (target != null) focusPoint = target.position + Vector3.up * lookHeight;
        if (lockCursor) SetCursorLocked(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            SetCursorLocked(Cursor.lockState != CursorLockMode.Locked);
    }

    void LateUpdate()
    {
        if (target == null) return;

        bool canRotate = !holdRightMouseToRotate || Input.GetMouseButton(1);
        if (canRotate)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        Vector3 targetFocus = target.position + Vector3.up * lookHeight;
        focusPoint = Vector3.SmoothDamp(focusPoint, targetFocus, ref velocity, smoothTime);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = focusPoint - rotation * Vector3.forward * distance;
        transform.rotation = rotation;
    }

    private void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
