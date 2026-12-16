#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.XR.CoreUtils;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.IO;

[InitializeOnLoad]
public static class P3ProjectSetup
{
    const string ScenePath = "Assets/Scenes/P3_ShaderRenderingScene.unity";
    static P3ProjectSetup()
    {
        EditorApplication.delayCall += () =>
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && !File.Exists(ScenePath))
                CreateProjectScene();
        };
    }

    [MenuItem("P3 AR/Buat Ulang Scene Praktikum P3")]
    public static void CreateProjectScene()
    {
        EnsureFolder("Assets/Scenes"); EnsureFolder("Assets/Prefabs"); EnsureFolder("Assets/Materials");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Shader standard = Shader.Find("Standard");
        var cubeMat = new Material(standard) { name = "M_PBR_Cube" };
        cubeMat.color = new Color(0.18f, 0.48f, 0.95f);
        cubeMat.SetFloat("_Metallic", 0.15f); cubeMat.SetFloat("_Glossiness", 0.72f);
        AssetDatabase.CreateAsset(cubeMat, "Assets/Materials/M_PBR_Cube.mat");
        var shadowShader = Shader.Find("Custom/ARShadowReceiver");
        var shadowMat = new Material(shadowShader) { name = "M_ShadowPlane" };
        AssetDatabase.CreateAsset(shadowMat, "Assets/Materials/M_ShadowPlane.mat");
        var depthShader = Shader.Find("Custom/DepthMask");
        var depthMat = new Material(depthShader) { name = "M_DepthMask" };
        AssetDatabase.CreateAsset(depthMat, "Assets/Materials/M_DepthMask.mat");

        var sessionGO = new GameObject("AR Session"); sessionGO.AddComponent<ARSession>();
        var originGO = new GameObject("XR Origin (AR)");
        var origin = originGO.AddComponent<XROrigin>();
        var cameraGO = new GameObject("AR Camera");
        cameraGO.tag = "MainCamera";
        cameraGO.transform.SetParent(originGO.transform, false);
        cameraGO.transform.localPosition = Vector3.zero;
        cameraGO.AddComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        cameraGO.AddComponent<ARCameraManager>();
        cameraGO.AddComponent<ARCameraBackground>();
        origin.Camera = cameraGO.GetComponent<Camera>();

        var planeGO = GameObject.CreatePrimitive(PrimitiveType.Quad);
        planeGO.name = "AR Default Plane";
        Object.DestroyImmediate(planeGO.GetComponent<MeshCollider>());
        planeGO.AddComponent<ARPlane>();
        planeGO.AddComponent<ARPlaneMeshVisualizer>();
        planeGO.GetComponent<MeshRenderer>().sharedMaterial = shadowMat;
        PrefabUtility.SaveAsPrefabAsset(planeGO, "Assets/Prefabs/AR Default Plane.prefab");
        Object.DestroyImmediate(planeGO);

        var planeManager = originGO.AddComponent<ARPlaneManager>();
        planeManager.planePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/AR Default Plane.prefab");
        planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
        originGO.AddComponent<ARPointCloudManager>();
        originGO.AddComponent<ARRaycastManager>();
        var placement = originGO.AddComponent<ARTapPlacement>();
        placement.objectMaterial = cubeMat; placement.depthMaskMaterial = depthMat;

        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional; light.intensity = 1f;
        light.shadows = LightShadows.Soft;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        var estimator = lightGO.AddComponent<ARLightEstimator>();
        estimator.arCameraManager = cameraGO.GetComponent<ARCameraManager>();

        var canvasGO = new GameObject("P3 HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
        var status = CreateText(canvasGO.transform, "Status", new Vector2(0,1), new Vector2(0,1), new Vector2(24,-28), new Vector2(850,180), 32, TextAnchor.UpperLeft);
        var instruction = CreateText(canvasGO.transform, "Instruction", new Vector2(0.5f,0), new Vector2(0.5f,0), new Vector2(0,70), new Vector2(950,120), 30, TextAnchor.MiddleCenter);
        status.text = "P3 AR SHADER\nMenyiapkan kamera...";
        instruction.text = "Arahkan kamera ke lantai bertekstur.";
        var hud = canvasGO.AddComponent<P3StatusHUD>(); hud.session = sessionGO.GetComponent<ARSession>(); hud.planeManager = planeManager; hud.statusText = status; hud.instructionText = instruction;

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        ConfigureAndroid();
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("P3 AR siap", "Scene P3_ShaderRenderingScene sudah dibuat. Pastikan Google ARCore aktif di XR Plug-in Management untuk Android, lalu Build And Run ke HP yang mendukung ARCore.", "OK");
    }

    static Text CreateText(Transform parent, string name, Vector2 amin, Vector2 amax, Vector2 pos, Vector2 size, int fontSize, TextAnchor anchor)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>(); rt.anchorMin = amin; rt.anchorMax = amax; rt.pivot = new Vector2(amin.x, amin.y); rt.anchoredPosition = pos; rt.sizeDelta = size;
        var t = go.GetComponent<Text>(); t.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize = fontSize; t.color = Color.white; t.alignment = anchor; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }
    static void EnsureFolder(string path) { if (AssetDatabase.IsValidFolder(path)) return; var parent = Path.GetDirectoryName(path).Replace("\\", "/"); var name = Path.GetFileName(path); if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent); AssetDatabase.CreateFolder(parent, name); }
    static void ConfigureAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.raffi.p3arshader");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
    }
}
#endif
