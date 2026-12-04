using UnityEngine;
using UnityEngine.InputSystem;

public class TongueController : MonoBehaviour
{
    public InputActionReference grapple;
    private PlayerMovement playerMovement;
    [Header("Tongue Settings")]
    public Transform tongue;
    public float maxGrappleDistance = 6f;
    public float tongueSpeed = 20f;

    [Header("Detection")]
    public LayerMask grappleLayers;

    private Vector2 facingDirection = Vector2.right;
    private Vector3 initialTongueScale;
    private bool tongueActive = false;
    private bool tongueExtending = false;

    private float currentLength = 0f;
    private float targetLength = 0f;

    private Transform grappleTarget;

    private void OnEnable()
    {
        grapple.action.Enable();
    }

    private void OnDisable()
    {
        grapple.action.Disable();
    }

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        initialTongueScale = tongue.localScale;
        tongue.gameObject.SetActive(false);
    }

    void Update()
    {
        UpdateFacingDirection();

        if (grapple.action.WasPressedThisFrame())
        {
            StartTongue();
        }

        if (grapple.action.WasReleasedThisFrame())
        {
            StopTongue();
        }

        if (tongueActive)
        {
            UpdateTongue();
        }
    }

    void UpdateFacingDirection()
    {
        Vector2 movement = playerMovement.MoveInput;

        if (movement != Vector2.zero)
        {
            facingDirection = movement.normalized;
        }
    }

    void StartTongue()
    {
        tongueActive = true;
        tongueExtending = true;

        currentLength = 0f;
        targetLength = maxGrappleDistance;
        grappleTarget = null;

        tongue.gameObject.SetActive(true);
    }

    void StopTongue()
    {
        tongueActive = false;
        tongueExtending = false;
        grappleTarget = null;

        tongue.gameObject.SetActive(false);
    }

    void UpdateTongue()
    {
        if (tongueExtending)
        {
            currentLength = Mathf.MoveTowards(
                currentLength,
                targetLength,
                tongueSpeed * Time.deltaTime
            );

            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                facingDirection,
                currentLength,
                grappleLayers
            );

            if (hit.collider != null)
            {
                Debug.Log("Hit: " + hit.collider.name + " | Distance: " + hit.distance);
                currentLength = hit.distance;
                tongueExtending = false;

                if (hit.collider.CompareTag("grappleable"))
                {
                    grappleTarget = hit.transform;
                    Debug.Log("Grappled onto: " + grappleTarget.name);
                }
                else
                {
                    Debug.Log("Hit an object that cannot be grappled.");
                }
            }

            if (currentLength >= maxGrappleDistance)
            {
                currentLength = maxGrappleDistance;
                tongueExtending = false;
            }
        }

        UpdateTongueVisual();
    }

    void UpdateTongueVisual()
    {
        tongue.right = facingDirection;

        tongue.position = transform.position +
            (Vector3)(facingDirection * currentLength * 0.5f);

        tongue.localScale = new Vector3(
            currentLength,
            initialTongueScale.y,
            initialTongueScale.z
        );
    }
}

