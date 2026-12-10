using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public UnityEvent onInteract;
    [SerializeField]
    private string interactionText = "Condition goes Here";
    public string PromptText => interactionText;

    private void OnTriggerEnter(Collider other)
    {
        InteractionPromptManager.Instance.ShowPrompt(interactionText, transform);
    }

    private void OnTriggerExit(Collider other)
    {
        InteractionPromptManager.Instance.HidePrompt();
    }

    public void Interact()
    {
        onInteract?.Invoke();
    }
}