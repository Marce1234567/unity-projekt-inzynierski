using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Rigidbody))]
public class Ruchomaplatforma : MonoBehaviour
{
    [Header("Predkosc platformy")]
    public float speed = 2f;

    [Header("Ruch gora - dol (Y)")]
    public bool moveUpDown = true;
    public float height = 3f;

    [Header("Ruch przod - tyl (Z)")]
    public bool moveForwardBack = false;
    public float distance = 3f;

    [Header("Ruch lewo - prawo (X)")]
    public bool moveLeftRight = false;
    public float sideDistance = 3f;

    private Rigidbody rb;
    private Vector3 startPos;
    private Vector3 lastPosition;
    private float movementTime;

    public Vector3 PlatformDelta { get; private set; }
    public Vector3 PlatformVelocity { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousSpeculative;
    }

    private void Start()
    {
        startPos = rb.position;
        lastPosition = rb.position;
    }

    private void FixedUpdate()
    {
        movementTime += Time.fixedDeltaTime;

        float movement = Mathf.Sin(movementTime * speed);

        float x = moveLeftRight
            ? movement * sideDistance : 0f;

        float y = moveUpDown
            ? movement * height : 0f;

        float z = moveForwardBack
            ? movement * distance : 0f;

        Vector3 targetPosition = new Vector3(
            startPos.x + x,
            startPos.y + y,
            startPos.z + z
        );

        PlatformDelta = targetPosition - lastPosition;

        PlatformVelocity =
            PlatformDelta / Time.fixedDeltaTime;

        rb.MovePosition(targetPosition);

        lastPosition = targetPosition;
    }
}