using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(Light))]
public class ARLightEstimator : MonoBehaviour
{
    [Header("Referensi AR Camera Manager")]
    public ARCameraManager arCameraManager;
    private Light targetLight;
    private float defaultIntensity = 1.0f;

    void Awake()
    {
        targetLight = GetComponent<Light>();
        defaultIntensity = targetLight.intensity;
    }

    void OnEnable()
    {
        if (arCameraManager != null)
        {
            arCameraManager.requestedLightEstimation = LightEstimation.AmbientIntensity |
                LightEstimation.AmbientColor | LightEstimation.MainLightColor |
                LightEstimation.MainLightDirection | LightEstimation.MainLightIntensity |
                LightEstimation.MainLightColorTemperature;
            arCameraManager.frameReceived += OnCameraFrameReceived;
        }
    }

    void OnDisable()
    {
        if (arCameraManager != null) arCameraManager.frameReceived -= OnCameraFrameReceived;
    }

    private void OnCameraFrameReceived(ARCameraFrameEventArgs args)
    {
        var estimate = args.lightEstimation;
        if (estimate.averageBrightness.HasValue)
            targetLight.intensity = Mathf.Clamp(estimate.averageBrightness.Value * defaultIntensity, 0.15f, 2.0f);
        if (estimate.averageColorTemperature.HasValue)
        {
            targetLight.useColorTemperature = true;
            targetLight.colorTemperature = estimate.averageColorTemperature.Value;
        }
        if (estimate.colorCorrection.HasValue)
            targetLight.color = estimate.colorCorrection.Value;
        if (estimate.mainLightDirection.HasValue)
            targetLight.transform.rotation = Quaternion.LookRotation(estimate.mainLightDirection.Value);
        if (estimate.mainLightColor.HasValue)
            targetLight.color = estimate.mainLightColor.Value;
        if (estimate.mainLightIntensityLumens.HasValue)
            targetLight.intensity = Mathf.Clamp(estimate.mainLightIntensityLumens.Value / 1000f, 0.15f, 2.0f);
    }
}
