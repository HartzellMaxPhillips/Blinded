
using UnityEngine;
using TMPro;
using System.Collections;

public class GlassFillGame : MonoBehaviour
{
    [Header("References")]
    public SimplePOVCharacterController playerController;
    public Transform playerCamera;
    public Transform minigameCameraPosition;
    public MouseHandController mouseHand;

    [Header("UI")]
    public TMP_Text interactionText;
    public GameObject minigameUI;

    [Header("Settings")]
    public float cameraMoveDuration = 1f;
    public KeyCode interactKey = KeyCode.F;
    public KeyCode exitKey = KeyCode.Escape;

    [Header("Reset Settings")] 
    public Rigidbody[] resetObjects;

    private Vector3[] originalPositions;
    private Quaternion[] originalRotations;

    private bool playerInRange = false;
    private bool minigameActive = false;
    private bool transitioning = false;

    private Vector3 originalCameraPosition;
    private Quaternion originalCameraRotation;

    void Start()
    {
        interactionText.gameObject.SetActive(false);
        minigameUI.SetActive(false);
        
        // Save original objects positions
        originalPositions = new Vector3[resetObjects.Length];
        originalRotations = new Quaternion[resetObjects.Length];

        for (int i = 0; i < resetObjects.Length; i++)
        {
            originalPositions[i] = resetObjects[i].position;
            originalRotations[i] = resetObjects[i].rotation;
        }
    }

    void Update()
    {
        // Player enters interaction range
        if (playerInRange && !minigameActive && !transitioning)
        {
            if (Input.GetKeyDown(interactKey))
            {
                StartCoroutine(EnterMinigame());
            }
        }

        // Exit minigame
        if (minigameActive && !transitioning)
        {
            if (Input.GetKeyDown(exitKey))
            {
                StartCoroutine(ExitMinigame());
            }
            
            // Reset minigame
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetMinigame();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (!minigameActive)
                interactionText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (!minigameActive)
                interactionText.gameObject.SetActive(false);
        }
    }

    IEnumerator EnterMinigame()
    {
        transitioning = true;

        interactionText.gameObject.SetActive(false);

        // Save original camera position
        originalCameraPosition = playerCamera.localPosition;
        originalCameraRotation = playerCamera.localRotation;

        // Disable player movement and unlock mouse
        playerController.SetControlsEnabled(false);

        // Move camera to minigame position
        yield return StartCoroutine(MoveCamera(
            minigameCameraPosition.position,
            minigameCameraPosition.rotation
        ));
        
        mouseHand.SetHandActive(true);
        minigameActive = true;
        minigameUI.SetActive(true);

        transitioning = false;
    }

    IEnumerator ExitMinigame()
    {
        transitioning = true;

        minigameUI.SetActive(false);

        // Return camera to original position
        Vector3 worldPosition = playerCamera.parent != null
            ? playerCamera.parent.TransformPoint(originalCameraPosition)
            : originalCameraPosition;

        Quaternion worldRotation = playerCamera.parent != null
            ? playerCamera.parent.rotation * originalCameraRotation
            : originalCameraRotation;

        yield return StartCoroutine(MoveCamera(
            worldPosition,
            worldRotation
        ));

        mouseHand.SetHandActive(false);
        minigameActive = false;

        // Restore player controls and mouse
        playerController.SetControlsEnabled(true);

        // Restore interaction prompt if still in range
        if (playerInRange)
            interactionText.gameObject.SetActive(true);

        transitioning = false;
    }

    IEnumerator MoveCamera(Vector3 targetPosition, Quaternion targetRotation)
    {
        Vector3 startPosition = playerCamera.position;
        Quaternion startRotation = playerCamera.rotation;

        float elapsed = 0f;

        while (elapsed < cameraMoveDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / cameraMoveDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            playerCamera.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            playerCamera.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                t
            );

            yield return null;
        }

        playerCamera.position = targetPosition;
        playerCamera.rotation = targetRotation;
    }
    
    public void ResetMinigame()
    {
        // Reset mouse hand
        mouseHand.ResetHand();

        // Reset all registered objects
        for (int i = 0; i < resetObjects.Length; i++)
        {
            Rigidbody rb = resetObjects[i];

            if (rb == null)
                continue;

            // Restore physics
            rb.isKinematic = false;

            // Clear movement
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // Restore original position and rotation
            rb.position = originalPositions[i];
            rb.rotation = originalRotations[i];
        }

        // Reset glass filling
        GlassFilling glass = FindAnyObjectByType<GlassFilling>();

        if (glass != null)
        {
            glass.currentFill = 0f;
            glass.isPouring = false;
            glass.ResetGlass();
        }

        Debug.Log("Minigame Reset!");
    }
}
