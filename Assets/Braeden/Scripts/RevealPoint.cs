using UnityEngine;

/// <summary>
/// Marks this object as the hand for total blindness. Surfaces within the radius
/// show in dim grey. Put it on a hand, or on the player's hold point.
/// Only one should be enabled at a time. The last one to update wins.
/// </summary>
public class RevealPoint : MonoBehaviour
{
    [Tooltip("How far from this object surfaces are revealed, in metres.")]
    [SerializeField] private float radius = 0.4f;

    private static readonly int RevealPointId = Shader.PropertyToID("_BlindRevealPoint");

    // LateUpdate so the point is read after the hand has finished moving this frame.
    private void LateUpdate()
    {
        Vector3 p = transform.position;
        Shader.SetGlobalVector(RevealPointId, new Vector4(p.x, p.y, p.z, radius));
    }

    // A radius of 0 tells the shader there is no reveal point.
    private void OnDisable()
    {
        Shader.SetGlobalVector(RevealPointId, Vector4.zero);
    }
}
