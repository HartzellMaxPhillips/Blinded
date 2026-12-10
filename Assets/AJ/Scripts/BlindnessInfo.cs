using UnityEngine;

[CreateAssetMenu(
    fileName = "New Blindness Info",
    menuName = "Blindness Simulation/Blindness Info"
)]
public class BlindnessInfo : ScriptableObject
{
    [Header("Basic Information")]
    public string blindnessName;

    [TextArea(3, 6)]
    public string description;

    [Header("Statistics")]
    [TextArea(2, 4)]
    public string prevalence;

    [Header("Symptoms")]
    [TextArea(3, 6)]
    public string symptoms;

    [Header("Treatment")]
    [TextArea(3, 6)]
    public string treatments;

    [Header("Additional Information")]
    [TextArea(3, 6)]
    public string additionalInfo;
}