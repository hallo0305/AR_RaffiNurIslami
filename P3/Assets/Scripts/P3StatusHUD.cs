using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class P3StatusHUD : MonoBehaviour
{
    public ARSession session;
    public ARPlaneManager planeManager;
    public Text statusText;
    public Text instructionText;
    float delta;

    void Update()
    {
        delta += (Time.unscaledDeltaTime - delta) * 0.1f;
        int fps = delta > 0 ? Mathf.RoundToInt(1f / delta) : 0;
        int planes = planeManager != null ? planeManager.trackables.count : 0;
        string state = ARSession.state.ToString();
        if (statusText != null)
            statusText.text = "P3 AR SHADER\nFPS: " + fps + " | Plane: " + planes + "\nTracking: " + state;
        if (instructionText != null)
            instructionText.text = planes == 0 ? "Arahkan kamera ke lantai/meja bertekstur dan gerakkan perlahan." : "Ketuk bidang terdeteksi untuk meletakkan objek uji.";
    }
}
