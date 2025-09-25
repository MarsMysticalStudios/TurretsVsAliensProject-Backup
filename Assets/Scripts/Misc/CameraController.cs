using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraController : MonoBehaviour
{


    [Header ("Zoom Settings")]

    [SerializeField] private float zoomSpeed;
    [SerializeField] private float zoomMin;
    [SerializeField] private float zoomMax;

    // Update is called once per frame
    void Update()
    {
        HandleZoom();
    }

    void HandleZoom()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
       
        if (scrollInput != 0)
        {
            float zoomAmount = scrollInput * zoomSpeed;
            Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize - zoomAmount, zoomMin, zoomMax);
        }
        else if (Input.GetMouseButton(2))
        {
            Camera.main.orthographicSize = zoomMin;
        }
        
    }
}
