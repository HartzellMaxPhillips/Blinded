using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class BlindnessSwitcher : MonoBehaviour
{
    [Serializable]
    public class Condition
    {
        public string name;
        public Material material;
    }

    [SerializeField] private UniversalRendererData rendererData;
    [SerializeField] private List<Condition> conditions = new List<Condition>();

    private FullScreenPassRendererFeature pass;
    private Material originalMaterial;

    private void OnEnable()
    {
        foreach (ScriptableRendererFeature feature in rendererData.rendererFeatures)
        {
            if (feature is FullScreenPassRendererFeature fullScreen) pass = fullScreen;
        }

        if (pass == null)
        {
            Debug.LogWarning("BlindnessSwitcher found no Full Screen Pass feature on the renderer. No filter will show.", this);
            return;
        }

        originalMaterial = pass.passMaterial;
    }

    private void OnDisable()
    {
        if (pass == null) return;

        pass.SetActive(false);
        pass.passMaterial = originalMaterial;
    }

    public void Apply(string conditionName)
    {
        if (pass == null) return;

        foreach (Condition c in conditions)
        {
            if (c.material != null && string.Equals(c.name, conditionName, StringComparison.OrdinalIgnoreCase))
            {
                pass.passMaterial = c.material;
                pass.SetActive(true);
                return;
            }
        }

        pass.SetActive(false);
    }
}
