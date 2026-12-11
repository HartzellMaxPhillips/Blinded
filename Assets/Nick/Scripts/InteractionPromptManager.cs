using TMPro;
using UnityEngine;

public class InteractionPromptManager : MonoBehaviour
{
    public static InteractionPromptManager Instance;

    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private TextMeshProUGUI promptText;

    private Transform target;

    [SerializeField]
    private Vector3 offset = new Vector3(0, 0.6f, 0);

    private void Awake()
    {
        Instance = this;

        promptCanvas.SetActive(false);
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        transform.position = target.position + offset;
    }

    public void ShowPrompt(string text, Transform targetTransform)
    {
        target = targetTransform;

        promptText.text = text;
        promptCanvas.SetActive(true);
    }

    public void HidePrompt()
    {
        target = null;

        promptCanvas.SetActive(false);
    }
}
