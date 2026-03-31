using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5.0f;
    public float zoomSpeed = 2.0f;
    public float rotationSpeed = 200.0f;
    public float minDistance = 2.0f;
    public float maxDistance = 20.0f;

    private float currentYaw = 0.0f;

    private void LateUpdate()
    {
        //zoom
        var scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        //rotate
        if(Input.GetMouseButton(1))
        {
            currentYaw += Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;

        }

        var rotation = Quaternion.Euler(20f, currentYaw, 0);
        var offset = rotation * Vector3.forward * -distance;

        transform.position = target.position + offset;
        transform.LookAt(target);
    }
}
