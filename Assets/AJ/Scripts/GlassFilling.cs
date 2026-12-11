
using UnityEngine;

public class GlassFilling : MonoBehaviour
{
    [Header("Fill Settings")]
    [Range(0f, 1f)]
    public float currentFill = 0f;

    [Range(0f, 1f)]
    public float targetFill = 0.7f;

    [Range(0f, 1f)]
    public float minimumFill = 0.65f;

    [Range(0f, 1f)]
    public float maximumFill = 0.8f;

    public float fillSpeed = 0.15f;

    [Header("Shader Settings")]
    public Renderer liquidRenderer;

    // Must match the Float property name in your shader.
    public string fillProperty = "_Fill";

    private Material liquidMaterial;

    [Header("State")]
    public bool isPouring = false;
    public bool isComplete = false;
    
    [Header("Audio")]
    public AudioSource pouringAudio;
    public AudioSource interactionAudio;

    public AudioClip successSound;
    public AudioClip failureSound;

    private void Start()
    {
        if (liquidRenderer != null)
        {
            // Creates a material instance for this object,
            // preventing changes to other objects using the same material.
            liquidMaterial = liquidRenderer.material;
        }
        else
        {
            Debug.LogError("Liquid Renderer has not been assigned!");
        }

        UpdateLiquidVisual();
    }

    private void Update()
    {
        if (isPouring && !isComplete)
        {
            currentFill += fillSpeed * Time.deltaTime;

            currentFill = Mathf.Clamp01(currentFill);

            UpdateLiquidVisual();

            if (currentFill > maximumFill)
            {
                Failure();
            }
        }
    }

    public void StartPouring()
    {
        if (isComplete)
            return;

        if (isPouring)
            return;

        isPouring = true;

        if (pouringAudio != null && !pouringAudio.isPlaying)
        {
            pouringAudio.Play();
        }
    }

    public void StopPouring()
    {
        if (!isPouring)
            return;

        isPouring = false;

        if (pouringAudio != null)
        {
            pouringAudio.Stop();
        }

        if (currentFill >= minimumFill &&
            currentFill <= maximumFill)
        {
            Success();
        }
    }

    private void UpdateLiquidVisual()
    {
        if (liquidMaterial != null)
        {
            liquidMaterial.SetFloat(fillProperty, currentFill);
        }
    }

    public void Success()
    {
        isPouring = false;
        isComplete = true;

        if (pouringAudio != null)
            pouringAudio.Stop();

        if (interactionAudio != null && successSound != null)
            interactionAudio.PlayOneShot(successSound);

        Debug.Log("Glass filled successfully!");
    }

    public void Failure()
    {
        isPouring = false;
        isComplete = true;

        if (pouringAudio != null)
            pouringAudio.Stop();

        if (interactionAudio != null && failureSound != null)
            interactionAudio.PlayOneShot(failureSound);

        Debug.Log("Glass overfilled!");
    }

    public void ResetGlass()
    {
        currentFill = 0f;
        isPouring = false;
        isComplete = false;

        UpdateLiquidVisual();
    }
}
