using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// When the player collides with this object, the player will be able to climb the ladder
public class LadderWall : MonoBehaviour
{
    private GroundedCharacterController player;
    private PlayerInput playerInput;
    private GameObject playerGameObject;
    private Rigidbody playerRigidbody;
    private AbilityModuleManager abilityModuleManager;
    private AbilityModule wallSlidingModule;
    private float defaultGravity;

    void Awake() {
        playerGameObject = GameObject.Find("Player");

        player = playerGameObject.GetComponent<GroundedCharacterController>();
        playerInput = playerGameObject.GetComponent<PlayerInput>();
        playerRigidbody = playerGameObject.GetComponent<Rigidbody>();
        abilityModuleManager = playerGameObject.GetComponent<AbilityModuleManager>();
        //wallSlidingModule    = abilityModuleManager.GetModuleWithName("WallSlidingModule");
        defaultGravity = player.GetConstantGravity();
    }


    // On collision enter ?
    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject == playerGameObject) {
            player.SetConstantGravity(0);
            playerInput.enabled = false;
            playerRigidbody.velocity = Vector3.zero;


            //wallSlidingModule.EndModule();
        }


        // Remove edge jump and wall slide, but keep wall jump only for the ladder
    }

    // On player collision with the ladder
    void OnCollisionStay(Collision collision) {

        if (collision.gameObject == playerGameObject) {
          // Get vertical axis inputs

            float verticalInput = Input.GetAxis("Horizontal");
            // Debug.Log("Collided with ladder : " + playerRigidbody.velocity +" " +verticalInput);
            //Debug.Log(player.GetControlledCollider().IsTouchingEdge() + " " + player.GetControlledCollider().IsGrounded());

      
            if (verticalInput > 0) {
                // Debug.Log("Climbing up");
                player.GetControlledCollider().SetVelocity(new Vector2(0, 5));
            } else if (verticalInput < 0) {
                // Debug.Log("Climbing down");
                if(player.GetControlledCollider().IsGrounded()) {
                    player.SetConstantGravity(defaultGravity);
                    playerInput.enabled = true;
                } else {
                    player.GetControlledCollider().SetVelocity(new Vector2(0, -5));
                }
            } else {
                // Debug.Log("Not climbing");
                player.GetControlledCollider().SetVelocity(new Vector2(0, 0));
            }

            
        }
    }

    // On player exit from the ladder
    void OnCollisionExit(Collision collision) {
        if (collision.gameObject == playerGameObject) {
            player.SetConstantGravity(defaultGravity);
            playerInput.enabled = true;
            //wallSlidingModule.StartModule();

        }
    }

   
}
