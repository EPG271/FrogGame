using UnityEngine;
using UnityEngine.InputSystem;

public class TongueController : MonoBehaviour
{
    public InputActionReference grapple;

    [Header("Tongue Settings")]
    public Transform tongue;
    public float maxGrappleDistance = 6f;
    public float tongueSpeed = 20f;

    [Header("Detection")]
    public LayerMask grappleLayers;

    private PlayerMovement playerMovement;

    private Vector2 facingDirection = Vector2.right;
    private Vector3 initialTongueScale;

    private bool tongueActive = false;
    private bool tongueExtending = false;
    private bool tongueRetracting = false;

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

        if (playerMovement != null)
            playerMovement.SetMovementLocked(false);
    }

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();

        initialTongueScale = tongue.localScale;
        tongue.gameObject.SetActive(false);
    }

    void Update()
    {
        // Only update facing direction when the tongue isn't being used.
        if (!tongueActive)
        {
            UpdateFacingDirection();
        }

        // Start a tongue extension.
        if (grapple.action.WasPressedThisFrame() && !tongueActive)
        {
            StartTongue();
        }

        // Releasing the button starts retraction.
        if (grapple.action.WasReleasedThisFrame() && tongueActive)
        {
            BeginRetract();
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

        currentLength = 0f;
        targetLength = maxGrappleDistance;
        grappleTarget = null;

        playerMovement.SetMovementLocked(true);

        tongue.gameObject.SetActive(true);
    }

    void BeginRetract()
    {
        tongueExtending = false;
        tongueRetracting = true;
        grappleTarget = null;
    }

    void FinishRetract()
    {
        tongueActive = false;
        tongueExtending = false;
        tongueRetracting = false;

        currentLength = 0f;

        tongue.gameObject.SetActive(false);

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
                    Debug.Log("Grappled onto: " + grappleTarget.name);
                }
                else
                {
                    Debug.Log("Hit an object that cannot be grappled.");
                    BeginRetract();
                }
            }

            // Nothing was hit within the maximum distance.
            if (tongueExtending && currentLength >= maxGrappleDistance)
            {
                currentLength = maxGrappleDistance;
                BeginRetract();
            }
        }

        // Retract the tongue gradually.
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

