using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelParalax : MonoBehaviour
{

    public GameObject[] backgrounds;
    public float[] backgroundSpeeds;

    public GameObject player;

    public CameraController cameraController;


    void Start()
    {
        if(player == null) {
            player = GameObject.Find("Player");
        }
 
        
    }

    void Update()
    {
        if(player == null) return;
        // Make the background move legerly slower than the player 

        if(cameraController != null && cameraController.CameraNeedStopMoving()) {
            return;
        }
        
        for (int i = 0; i < backgrounds.Length; i++)
        {
            var panel = backgrounds[i];
            var speed = backgroundSpeeds[i];



            // Make the background move legerly slower than the player when the player moves to the right or left
            var playerSpeed = player.GetComponent<GroundedCharacterController>().GetControlledCollider().GetVelocity().x;
            var backgroundSpeed = -(playerSpeed * speed);
            panel.transform.position = new Vector3(panel.transform.position.x + backgroundSpeed * Time.deltaTime, panel.transform.position.y, panel.transform.position.z);


            // // If we reach the border of a background, we move it to the other side
            // var panelWidth = panel.GetComponent<Image>().rectTransform.rect.width / 2;
            // Debug.Log("panelWidth: " + panelWidth + " panel.transform.position.x: " + panel.transform.position.x);
            // if (panel.transform.position.x < -panelWidth)
            // {
            //     panel.transform.position = new Vector3(panelWidth, panel.transform.position.y, panel.transform.position.z);
            // }
            // else if (panel.transform.position.x > panelWidth)
            // {
            //     panel.transform.position = new Vector3(-panelWidth, panel.transform.position.y, panel.transform.position.z);
            // }
            


    
                  
            

            



        }

        
    }
}
