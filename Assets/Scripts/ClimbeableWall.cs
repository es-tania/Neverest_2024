using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClimbeableWall : MonoBehaviour
{
    public GameObject player;
    private BoxCollider collider;
    private Collider playerCollider;

    public KeyCode climbKey = KeyCode.E;

    private bool isClimbing = false;

    private ControlledCollider controlledCollider;
    private GroundedCharacterController groundedCharacterController;


    public AudioClip[] pickIceSounds;
    private AudioClip currentlyPlayingSound;


    private PlayerInput playerInput;
    private Rigidbody rb;

    private float startGravity;

    private AudioSource audioSource;

    void Start()
    {

        if(player == null){
            player = GameObject.Find("Player");
        }

        if(player != null) {
            playerCollider = player.GetComponent<CapsuleCollider>();
            playerInput = player.GetComponent<PlayerInput>();
            groundedCharacterController = player.GetComponent<GroundedCharacterController>();
            controlledCollider = groundedCharacterController.GetControlledCollider();
            rb = player.GetComponent<Rigidbody>();
        }


        audioSource = gameObject.AddComponent<AudioSource>();
    

        collider = GetComponent<BoxCollider>();
        collider.isTrigger = true;
        
    }


    void StartClimbing() {
        isClimbing = true;

        // playerInput.enabled = false;
        startGravity = groundedCharacterController.GetConstantGravity();
        groundedCharacterController.SetConstantGravity(0);
        controlledCollider.SetVelocity(Vector2.zero);
        groundedCharacterController.enabled = false;



    }


    void EndClimbing() {
        isClimbing = false;

        rb.velocity = Vector3.zero;
        // playerInput.enabled = true;
        groundedCharacterController.enabled = true;
        groundedCharacterController.SetConstantGravity(startGravity);



    }                




    void UpdateClimbTrigger() {
        if(playerCollider.bounds.Intersects(collider.bounds)) {

            if(isClimbing && (Input.GetKeyDown(climbKey))) {
                EndClimbing();
                return;
            }

            if(!isClimbing && (Input.GetKeyDown(climbKey) || Input.GetKeyDown(KeyCode.Space))) {
                StartClimbing();
                return;
            }


            // check JUMP is pressed
            if(isClimbing && Input.GetKeyDown(KeyCode.Space)) {
                EndClimbing();
                groundedCharacterController.TryJumpNotGroundedJump();
                return;
            }

        } else {
            if(isClimbing) {
                EndClimbing();
                return;
            }
        }

    }

    void UpdateSound() {
        if(pickIceSounds.Length > 0) {
            if(currentlyPlayingSound == null) {
                currentlyPlayingSound = pickIceSounds[Random.Range(0, pickIceSounds.Length)];
                audioSource.clip = currentlyPlayingSound;
                audioSource.Play();
            } else {
                if(!audioSource.isPlaying) {
                    currentlyPlayingSound = null;
                } 
                
            }
        }

    }

    void Update()
    {

        if(player == null) return;

        UpdateClimbTrigger();

        if(!isClimbing) return;


        Vector2 velocity = new Vector2(0, 0);
        
        // Check vertical input
        if(Input.GetAxis("Vertical") > 0) {
            velocity.y = 1;
        } else if(Input.GetAxis("Vertical") < 0) {
            velocity.y = -1;
        }

        // Check horizontal input
        if(Input.GetAxis("Horizontal") > 0) {
            velocity.x = 1;
        } else if(Input.GetAxis("Horizontal") < 0) {
            velocity.x = -1;
        }

        
        rb.velocity = velocity * 5;

        // if velocity is not 0, play sound
        if(velocity != Vector2.zero) {
            UpdateSound();
        }
        
    }
}
