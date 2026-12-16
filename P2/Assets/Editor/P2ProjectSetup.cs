using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.XR.CoreUtils;

public static class P2ProjectSetup
{
    const string ScenePath = "Assets/Scenes/P2_TrackingDiagnosticsScene.unity";

    [MenuItem("P2 AR/Buat Scene Diagnostik P2")]
    public static void CreateScene()
    {
        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Prefabs");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        new GameObject("AR Session").AddComponent<ARSession>();
        GameObject origin = new GameObject("XR Origin (Mobile AR)");
        XROrigin xrOrigin = origin.AddComponent<XROrigin>();

        GameObject offset = new GameObject("Camera Offset");
        offset.transform.SetParent(origin.transform, false);
        GameObject cameraObject = new GameObject("AR Camera");
        cameraObject.transform.SetParent(offset.transform, false);
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 100f;
        cameraObject.AddComponent<ARCameraManager>();
        cameraObject.AddComponent<ARCameraBackground>();
        xrOrigin.Camera = cam;
        xrOrigin.CameraFloorOffsetObject = offset;

        ARPlaneManager planes = origin.AddComponent<ARPlaneManager>();
        origin.AddComponent<ARPointCloudManager>();
        origin.AddComponent<ARRaycastManager>();
        planes.requestedDetectionMode = PlaneDetectionMode.Horizontal | PlaneDetectionMode.Vertical;

        GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        plane.name = "AR Default Plane";
        Collider col = plane.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);
        plane.AddComponent<ARPlane>();
        plane.AddComponent<ARPlaneMeshVisualizer>();
        Material pm = new Material(Shader.Find("Standard"));
        pm.color = new Color(0.15f, 0.75f, 1f, 0.28f);
        pm.SetFloat("_Mode", 3);
        pm.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        pm.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        pm.SetInt("_ZWrite", 0);
        pm.EnableKeyword("_ALPHABLEND_ON");
        pm.renderQueue = 3000;
        plane.GetComponent<MeshRenderer>().sharedMaterial = pm;
        PrefabUtility.SaveAsPrefabAsset(plane, "Assets/Prefabs/AR_DefaultPlane.prefab");
        Object.DestroyImmediate(plane);
        planes.planePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/AR_DefaultPlane.prefab");

        GameObject canvasObj = new GameObject("Diagnostic Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);

        GameObject panel = new GameObject("Diagnostic Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasObj.transform, false);
        RectTransform pr = panel.GetComponent<RectTransform>();
        pr.anchorMin = new Vector2(0, 1); pr.anchorMax = new Vector2(0, 1);
        pr.pivot = new Vector2(0, 1); pr.anchoredPosition = new Vector2(18, -18);
        pr.sizeDelta = new Vector2(850, 610);
        panel.GetComponent<Image>().color = new Color(0, 0, 0, 0.68f);

        GameObject txtObj = new GameObject("DiagnosticText", typeof(RectTransform), typeof(Text));
        txtObj.transform.SetParent(panel.transform, false);
        RectTransform tr = txtObj.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
        tr.offsetMin = new Vector2(22, 18); tr.offsetMax = new Vector2(-18, -18);
        Text txt = txtObj.GetComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        txt.fontSize = 28; txt.color = Color.white;
        txt.alignment = TextAnchor.UpperLeft;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.text = "AR PIPELINE MONITOR\\nMenunggu data kamera...";

        ARPipelineMonitor hud = canvasObj.AddComponent<ARPipelineMonitor>();
        hud.diagnosticText = txt;
        hud.arCamera = cam;

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("P2 scene dibuat. Aktifkan Google ARCore di XR Plug-in Management > Android.");
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
