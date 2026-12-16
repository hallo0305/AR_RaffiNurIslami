using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public static class ARProjectSetup
{
    [InitializeOnLoadMethod]
    private static void SetupWhenPackagesReady()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/AR_Main.unity") == null)
                CreateProjectScene();
        };
    }

    [MenuItem("P1 AR/Buat Ulang Scene AR")]
    public static void CreateProjectScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var session = new GameObject("AR Session");
        session.AddComponent<ARSession>();

        var origin = new GameObject("XR Origin (Mobile AR)");
        origin.transform.position = Vector3.zero;

        var offset = new GameObject("Camera Offset");
        offset.transform.SetParent(origin.transform, false);

        var cameraObject = new GameObject("AR Camera");
        cameraObject.transform.SetParent(offset.transform, false);
        var cam = cameraObject.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cameraObject.AddComponent<ARCameraManager>();
        cameraObject.AddComponent<ARCameraBackground>();
        cameraObject.AddComponent<TrackedPoseDriver>();

        origin.AddComponent<ARPlaneManager>();
        origin.AddComponent<ARPointCloudManager>();
        origin.AddComponent<ARRaycastManager>();
        var tap = origin.AddComponent<TapToPlaceObject>();

        var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        plane.name = "AR Plane Visualization";
        plane.transform.localScale = new Vector3(0.1f, 1f, 0.1f);
        var planeRenderer = plane.GetComponent<MeshRenderer>();
        var planeMat = new Material(Shader.Find("Standard"));
        planeMat.color = new Color(0.2f, 0.75f, 1f, 0.22f);
        planeMat.SetFloat("_Mode", 3);
        planeMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        planeMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        planeMat.SetInt("_ZWrite", 0);
        planeMat.DisableKeyword("_ALPHATEST_ON");
        planeMat.EnableKeyword("_ALPHABLEND_ON");
        planeMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        planeMat.renderQueue = 3000;
        planeRenderer.sharedMaterial = planeMat;
        PrefabUtility.SaveAsPrefabAsset(plane, "Assets/Prefabs/ARPlaneVisualization.prefab");
        Object.DestroyImmediate(plane);

        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "AR Cube (10 cm)";
        cube.transform.localScale = Vector3.one * 0.1f;
        var cubeMat = new Material(Shader.Find("Standard"));
        cubeMat.color = new Color(0.12f, 0.55f, 0.95f);
        cube.GetComponent<MeshRenderer>().sharedMaterial = cubeMat;
        PrefabUtility.SaveAsPrefabAsset(cube, "Assets/Prefabs/AR_Cube.prefab");
        Object.DestroyImmediate(cube);

        tap.objectToPlace = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/AR_Cube.prefab");
        var planeManager = origin.GetComponent<ARPlaneManager>();
        planeManager.requestedDetectionMode = UnityEngine.XR.ARSubsystems.PlaneDetectionMode.Horizontal |
                                               UnityEngine.XR.ARSubsystems.PlaneDetectionMode.Vertical;
        planeManager.planePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ARPlaneVisualization.prefab");

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/AR_Main.unity", true)
        };
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/AR_Main.unity");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("P1 AR: Scene AR berhasil dibuat. Pastikan Android XR Plug-in Management > ARCore aktif.");
    }
}
