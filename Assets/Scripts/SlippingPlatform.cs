using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlippingPlatform : MonoBehaviour
{
    public AudioController audioController;

    public bool isSliding;
    private GroundedCharacterController player;
    private float defaultStoppingForce = 0;

    void Awake() {
        player = GameObject.Find("Player").GetComponent<GroundedCharacterController>();
        defaultStoppingForce = player.GetStoppingForceConstant();
        isSliding = false;

        if(audioController ==  null){
            audioController = FindObjectOfType<AudioController>();
        }

        
    }



    // The platform with this MonoBehavior let the player slip on it
    void OnCollisionStay(Collision collision) {
        if (collision.gameObject == player.gameObject) {
            player.SetStoppingForceConstant(0);
        }
        isSliding = true;
    }

    // The platform with this MonoBehavior let the player slip on it
    void OnCollisionExit(Collision collision) {
        if (collision.gameObject == player.gameObject) {
            player.SetStoppingForceConstant(defaultStoppingForce);
        }
        isSliding = false;
    }

    void Update()
    {
        if(audioController == null){
            return;
        }
        if(isSliding && (Input.GetAxis("Horizontal") < 1 && Input.GetAxis("Horizontal") > -1) && player.GetControlledCollider().GetVelocity().x != 0){
            audioController.PlaySlidingSong();
        } else{
            audioController.StopSlidingSong();
        }
    }
}