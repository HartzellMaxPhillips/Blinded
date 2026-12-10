using UnityEngine;
using TMPro;

public class BlindnessInfoDisplay : MonoBehaviour
{
    [Header("UI Text References")]
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public TMP_Text prevalenceText;
    public TMP_Text symptomsText;
    public TMP_Text treatmentsText;
    public TMP_Text additionalInfoText;

    // Updates the UI using the selected blindness asset
    public void DisplayInfo(BlindnessInfo info)
    {
        if (info == null)
        {
            Debug.LogWarning("No BlindnessInfo asset assigned!");
            return;
        }

        titleText.text = info.blindnessName;
        descriptionText.text = info.description;
        prevalenceText.text = info.prevalence;
        symptomsText.text = info.symptoms;
        treatmentsText.text = info.treatments;
        additionalInfoText.text = info.additionalInfo;
    }
}