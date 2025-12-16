using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    private bool cameraNeedStop = false;    
    private Camera camera;
    public GameObject targetFollow;

    public GameObject leftLimit;
    public GameObject rightLimit;


    void Start()
    {
        camera = GetComponent<Camera>();
        if (targetFollow == null) {
            targetFollow = GameObject.Find("Player");
        }

        if (leftLimit == null) {
            leftLimit = GameObject.Find("LeftLimit");
        }

        if (rightLimit == null) {
            rightLimit = GameObject.Find("RightLimit");
        }
        
    }

    public bool CameraNeedStopMoving() {
        return cameraNeedStop;
    }
    void Update()
    {
        bool flag1 = false;
        bool flag2 = false;
        if (targetFollow == null) return;

    
        // Make the camera follow the player
        Vector3 targetPosition = targetFollow.transform.position;
        targetPosition.z = transform.position.z;


        // Shift the camera to make the player look in left-bottom of the screen (legerly)
        targetPosition.x += 2.5f;
        targetPosition.y += 1.5f;
        int cameraFieldOfViewWidth = 2 * Mathf.RoundToInt(camera.orthographicSize * camera.aspect);
        if(leftLimit != null) {
            // if the player is too close to the left limit, the camera will not follow the player

            if (targetPosition.x - cameraFieldOfViewWidth / 2 < leftLimit.transform.position.x) {
                targetPosition.x = leftLimit.transform.position.x + cameraFieldOfViewWidth / 2;
                flag1 = true;
            } 
        }

        if(rightLimit != null) {
            if (targetPosition.x + cameraFieldOfViewWidth / 2 > rightLimit.transform.position.x) {
                targetPosition.x = rightLimit.transform.position.x - cameraFieldOfViewWidth / 2;
                flag2 = true;
            }
        }
        

        if(flag1 == true || flag2 == true) {
            cameraNeedStop = true;
        } else {
            cameraNeedStop = false;
        }
        transform.position = targetPosition;
   
    }
}
