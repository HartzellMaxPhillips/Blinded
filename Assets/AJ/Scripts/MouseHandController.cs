
using UnityEngine;

public class MouseHandController : MonoBehaviour
{
    [Header("References")]
    public Camera minigameCamera;
    public Rigidbody handRigidbody;

    [Header("Movement")]
    public float handDepth = 1.5f;
    public float handSpeed = 20f;

    [Header("Collision")]
    public float hardHitThreshold = 8f;

    [Header("Pickup")]
    public Transform holdPosition;
    public string pickupTag = "Pickup";
    
    [Header("Pouring")]
    public GlassFilling glassFilling;
    public string pitcherTag = "Pitcher";
    public float pouringDistance = 0.5f;
    
    [Header("Audio")]
    public AudioSource interactionAudio;

    public AudioClip pickupSound;
    public AudioClip dropSound;

    private bool isHoldingPitcher = false;

    private Vector3 targetPosition;
    private Vector3 previousPosition;

    private Vector3 originalHandPosition;
    private Quaternion originalHandRotation;

    private bool handActive = false;
    private Rigidbody touchingObject;
    private Rigidbody heldObject;

    void Start()
    {
        handRigidbody = GetComponent<Rigidbody>();

        previousPosition = transform.position;
        targetPosition = transform.position;

        originalHandPosition = transform.position;
        originalHandRotation = transform.rotation;
    }

    void Update()
    {
        if (!handActive)
            return;

        // Mouse movement
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = handDepth;

        targetPosition = minigameCamera.ScreenToWorldPoint(
            mousePosition
        );

        // Pick up object
        if (Input.GetMouseButtonDown(0))
        {
            if (heldObject == null && touchingObject != null)
            {
                PickUpObject(touchingObject);
                
                if (interactionAudio != null && pickupSound != null)
                {
                    interactionAudio.PlayOneShot(pickupSound);
                }
            }
        }

        // Release object
        if (Input.GetMouseButtonUp(0))
        {
            if (heldObject != null)
            {
                DropObject();
                
                if (interactionAudio != null && dropSound != null)
                {
                    interactionAudio.PlayOneShot(dropSound);
                }
            }
        }
        
        // Start pouring while holding Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isHoldingPitcher && heldObject != null && glassFilling != null)
            {
                float distance = Vector3.Distance(
                    heldObject.position,
                    glassFilling.transform.position
                );

                if (distance <= pouringDistance)
                {
                    glassFilling.StartPouring();
                }
            }
        }

// Stop pouring when Space is released
        if (Input.GetKeyUp(KeyCode.Space))
        {
            if (glassFilling != null)
            {
                glassFilling.StopPouring();
            }
        }

        previousPosition = targetPosition;
    }

    void FixedUpdate()
    {
        if (!handActive)
            return;

        // Move hand
        handRigidbody.MovePosition(
            Vector3.MoveTowards(
                handRigidbody.position,
                targetPosition,
                handSpeed * Time.fixedDeltaTime
            )
        );

        // Move held object
        if (heldObject != null)
        {
            heldObject.MovePosition(holdPosition.position);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody hitObject = collision.rigidbody;

        if (hitObject == null)
            return;

        if (collision.gameObject.CompareTag(pickupTag) || collision.gameObject.CompareTag(pitcherTag))
        {
            touchingObject = hitObject;
        }

        float impactSpeed = collision.relativeVelocity.magnitude;

        if (impactSpeed >= hardHitThreshold)
        {
            Debug.Log("Hard collision!");
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.rigidbody == touchingObject)
        {
            touchingObject = null;
        }
    }

    void PickUpObject(Rigidbody objectToPickUp)
    {
        heldObject = objectToPickUp;

        heldObject.isKinematic = true;

        // Check whether the object is a pitcher
        isHoldingPitcher = heldObject.CompareTag(pitcherTag);

        Debug.Log("Picked up object!");
    }

    void DropObject()
    {
        if (heldObject == null)
            return;

        // Stop pouring if pitcher is dropped
        if (isHoldingPitcher && glassFilling != null)
        {
            glassFilling.StopPouring();
        }

        heldObject.isKinematic = false;

        heldObject = null;
        touchingObject = null;

        isHoldingPitcher = false;

        Debug.Log("Dropped object!");
    }

    public void SetHandActive(bool active)
    {
        handActive = active;

        if (!active && heldObject != null)
        {
            DropObject();
        }

        if (active)
        {
            previousPosition = transform.position;
            targetPosition = transform.position;
        }
    }
    
    public void ResetHand()
    {
        // Release currently held object
        if (heldObject != null)
        {
            heldObject.isKinematic = false;
            heldObject = null;
        }

        // Clear collision references
        touchingObject = null;

        // Reset hand position
        handRigidbody.position = originalHandPosition;
        handRigidbody.rotation = originalHandRotation;

        // Reset target position
        targetPosition = originalHandPosition;
        previousPosition = originalHandPosition;
    }
}
