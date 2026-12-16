using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARRaycastManager))]
public class ARTapPlacement : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public Material objectMaterial;
    public Material depthMaskMaterial;
    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject placedRig;

    void Awake()
    {
        if (raycastManager == null) raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (Input.touchCount == 0 || Input.GetTouch(0).phase != TouchPhase.Began) return;
        if (raycastManager.Raycast(Input.GetTouch(0).position, hits, TrackableType.PlaneWithinPolygon))
            PlaceDemo(hits[0].pose);
    }

    void PlaceDemo(Pose pose)
    {
        if (placedRig != null) Destroy(placedRig);
        placedRig = new GameObject("P3_Demo_Shadow_DepthMask");
        placedRig.transform.SetPositionAndRotation(pose.position, pose.rotation);

        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Kubus_Uji_Shadow_And_Rendering";
        cube.transform.SetParent(placedRig.transform, false);
        cube.transform.localPosition = new Vector3(0, 0.12f, 0);
        cube.transform.localScale = new Vector3(0.22f, 0.22f, 0.22f);
        cube.GetComponent<Renderer>().material = objectMaterial;

        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.name = "Silinder_Uji_DepthMask_Tidak_Terlihat";
        cylinder.transform.SetParent(placedRig.transform, false);
        cylinder.transform.localPosition = new Vector3(0, 0.55f, -0.16f);
        cylinder.transform.localScale = new Vector3(0.16f, 0.55f, 0.16f);
        var renderer = cylinder.GetComponent<Renderer>();
        renderer.material = depthMaskMaterial;
        Destroy(cylinder.GetComponent<Collider>());
    }
}
