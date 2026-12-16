using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class ARPipelineMonitor : MonoBehaviour
{
    public Text diagnosticText;
    public Camera arCamera;
    private ARPlaneManager planeManager;
    private float deltaTime;
    private readonly StringBuilder info = new StringBuilder(512);

    void Awake()
    {
        planeManager = FindObjectOfType<ARPlaneManager>();
        if (arCamera == null) arCamera = Camera.main;
    }

    void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        float fps = deltaTime > 0f ? 1f / deltaTime : 0f;
        string state = ARSession.state.ToString();
        string reason = ARSession.notTrackingReason.ToString();
        Vector3 pos = arCamera != null ? arCamera.transform.position : Vector3.zero;
        Vector3 rot = arCamera != null ? arCamera.transform.eulerAngles : Vector3.zero;
        int planes = planeManager != null ? planeManager.trackables.count : 0;

        info.Clear();
        info.AppendLine("=== AR PIPELINE MONITOR (P2) ===");
        info.AppendLine($"Frame Rate (FPS) : {fps:F1} FPS");
        info.AppendLine($"Tracking State   : {state}");
        info.AppendLine($"Failure Reason   : {reason}");
        info.AppendLine("--------------------------------");
        info.AppendLine($"Posisi X,Y,Z     : ({pos.x:F2}, {pos.y:F2}, {pos.z:F2}) meter");
        info.AppendLine($"Rotasi (Yaw)     : {rot.y:F1} derajat");
        info.AppendLine($"Bidang Terdeteksi: {planes} bidang");
        if (fps < 30f) info.AppendLine("[PERINGATAN] FPS rendah.");
        if (reason == "InsufficientFeatures") info.AppendLine("[MITIGASI] Arahkan kamera ke area bertekstur.");
        if (reason == "ExcessiveMotion") info.AppendLine("[MITIGASI] Gerakkan perangkat lebih perlahan.");
        if (reason == "InsufficientLight") info.AppendLine("[MITIGASI] Tambahkan pencahayaan.");
        if (state != "SessionTracking") info.AppendLine("[INFO] Tracking belum stabil. Arahkan kamera perlahan.");
        if (diagnosticText != null) diagnosticText.text = info.ToString();
    }
}
