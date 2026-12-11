using UnityEngine;

public class PlayerInteractBubble : MonoBehaviour
{
    private Interactable currentTarget;
    private Interactable currentInteractable;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Interactable interactable))
        {
            currentTarget = interactable;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Interactable interactable) &&
            currentTarget == interactable)
        {
            currentTarget = null;
        }
    }
    private void Update()
    {
        CheckForInteractable();

        if (Input.GetMouseButtonDown(0))
        {
            currentInteractable?.Interact();
        }
    }

    private void CheckForInteractable()
    {
        if (currentTarget == null)
        {
            currentInteractable = null;
            return;
        }

        Vector3 origin = (transform.position + transform.forward * 0.5f) + Vector3.up + (Vector3.forward * 0.2f);
        Vector3 targetPos = currentTarget.transform.position;
        Vector3 dir = (targetPos - origin).normalized;

        float distance = Vector3.Distance(origin, targetPos) + 0.5f;

        Debug.DrawRay(origin, dir * distance, Color.red);

        if (Physics.Raycast(origin, dir, out RaycastHit hit, distance))
        {
            var interactable = hit.collider.GetComponent<Interactable>();

            if (interactable != null)
            {
                currentInteractable = hit.collider.GetComponent<Interactable>();
            }
            else
                currentInteractable = null;
        }
        else
        {
            currentInteractable = null;
        }
    }
}
