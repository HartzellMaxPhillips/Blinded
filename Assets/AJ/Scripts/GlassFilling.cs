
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

    public float fillSpeed = 0.2f;

    [Header("Liquid Visual")]
    public Transform liquidTransform;

    [Header("Game State")]
    public bool isPouring = false;
    public bool isComplete = false;

    void Update()
    {
        if (isPouring && !isComplete)
        {
            currentFill += fillSpeed * Time.deltaTime;

            currentFill = Mathf.Clamp01(currentFill);

            UpdateLiquidVisual();

            // Check for overfilling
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

        isPouring = true;
    }

    public void StopPouring()
    {
        isPouring = false;

        if (isComplete)
            return;

        // Check if fill amount is acceptable
        if (currentFill >= minimumFill &&
            currentFill <= maximumFill)
        {
            Success();
        }
    }

    public void Success()
    {
        isPouring = false;
        isComplete = true;

        Debug.Log("SUCCESS! Glass filled correctly.");

        // Add success effects here
    }

    public void Failure()
    {
        isPouring = false;
        isComplete = true;

        Debug.Log("FAILURE! Glass was overfilled.");

        // Add failure effects here
    }

    public void ResetGlass()
    {
        currentFill = 0f;
        isPouring = false;
        isComplete = false;

        UpdateLiquidVisual();
    }

    void UpdateLiquidVisual()
    {
        if (liquidTransform != null)
        {
            liquidTransform.localScale = new Vector3(
                0.074f,
                currentFill,
                0.074f
            );
        }
    }
}
