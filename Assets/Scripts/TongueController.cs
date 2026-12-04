
using UnityEngine;
using UnityEngine.InputSystem;

public class TongueController : MonoBehaviour
{
    public InputActionReference grapple;

    [Header("Tongue Settings")]
    public Transform tongue;
    public float maxGrappleDistance = 6f;
    public float tongueSpeed = 20f;

    [Header("Grapple Settings")]
    public float pullSpeed = 5f;
    public float pullStopDistance = 0.5f;

    [Header("Detection")]
    public LayerMask grappleLayers;

    private PlayerMovement playerMovement;

    private Vector2 facingDirection = Vector2.right;
    private Vector3 initialTongueScale;

    private bool tongueActive = false;
    private bool tongueExtending = false;
    private bool tongueRetracting = false;
    private bool tonguePulling = false;

    private float currentLength = 0f;
    private float targetLength = 0f;

    private Transform grappleTarget;
    private Vector2 grapplePoint;
    private Vector2 pullDestination;

    private void OnEnable()
    {
        grapple.action.Enable();
    }

    private void OnDisable()
    {
        grapple.action.Disable();

        if (playerMovement != null)
        {
            playerMovement.StopExternalMovement();
            playerMovement.SetMovementLocked(false);
        }
    }

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();

        initialTongueScale = tongue.localScale;
        tongue.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!tongueActive)
        {
            UpdateFacingDirection();
        }

        if (grapple.action.WasPressedThisFrame() && !tongueActive)
        {
            StartTongue();
        }

        if (grapple.action.WasReleasedThisFrame() && tongueActive)
        {
            if (grappleTarget != null)
            {
                StartPulling();
            }
            else if (!tongueRetracting)
            {
                BeginRetract();
            }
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
        tongueRetracting = false;
        tonguePulling = false;

        currentLength = 0f;
        targetLength = maxGrappleDistance;
        grappleTarget = null;

        playerMovement.SetMovementLocked(true);

        tongue.gameObject.SetActive(true);
    }

    void StartPulling()
    {
        tongueExtending = false;
        tonguePulling = true;

        // Stop a little before the surface of the block.
        pullDestination = grapplePoint -
            facingDirection * pullStopDistance;
    }

    void BeginRetract()
    {
        tongueExtending = false;
        tonguePulling = false;
        tongueRetracting = true;
    }

    void FinishRetract()
    {
        tongueActive = false;
        tongueExtending = false;
        tongueRetracting = false;
        tonguePulling = false;

        currentLength = 0f;
        grappleTarget = null;

        tongue.gameObject.SetActive(false);

        playerMovement.StopExternalMovement();
        playerMovement.SetMovementLocked(false);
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
                currentLength = hit.distance;
                tongueExtending = false;

                if (hit.collider.CompareTag("grappleable"))
                {
                    grappleTarget = hit.transform;
                    grapplePoint = hit.point;

                    Debug.Log("Grappled onto: " + grappleTarget.name);
                }
                else
                {
                    Debug.Log("Hit an object that cannot be grappled.");
                    BeginRetract();
                }
            }

            if (tongueExtending &&
                currentLength >= maxGrappleDistance)
            {
                currentLength = maxGrappleDistance;
                BeginRetract();
            }
        }

        if (tonguePulling)
        {
            UpdatePulling();
        }

        if (tongueRetracting)
        {
            currentLength = Mathf.MoveTowards(
                currentLength,
                0f,
                tongueSpeed * Time.deltaTime
            );

            if (currentLength <= 0f)
            {
                FinishRetract();
                return;
            }
        }

        UpdateTongueVisual();
    }

    void UpdatePulling()
    {
        Vector2 currentPosition = transform.position;

        Vector2 direction = (pullDestination - currentPosition).normalized;

        float remainingDistance =
            Vector2.Distance(currentPosition, pullDestination);

        if (remainingDistance <= 0.05f)
        {
            playerMovement.StopExternalMovement();

            tonguePulling = false;
            BeginRetract();
            return;
        }

        playerMovement.SetExternalVelocity(direction * pullSpeed);

        // Keep the tongue connected to the grapple point.
        currentLength = Vector2.Distance(
            currentPosition,
            grapplePoint
        );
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

