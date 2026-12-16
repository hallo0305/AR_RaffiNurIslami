using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARRaycastManager))]
public class TapToPlaceObject : MonoBehaviour
{
    [Header("Objek 3D yang diletakkan pada bidang")]
    public GameObject objectToPlace;

    private ARRaycastManager raycastManager;
    private GameObject spawnedObject;
    private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();

    private void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    private void Update()
    {
        if (Input.touchCount == 0 || objectToPlace == null) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        if (raycastManager.Raycast(touch.position, Hits, TrackableType.PlaneWithinPolygon))
        {
            Pose pose = Hits[0].pose;
            if (spawnedObject == null)
                spawnedObject = Instantiate(objectToPlace, pose.position, pose.rotation);
            else
                spawnedObject.transform.SetPositionAndRotation(pose.position, pose.rotation);
        }
    }
}
