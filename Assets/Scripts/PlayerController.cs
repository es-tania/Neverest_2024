using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// PlayerController class is responsible for controlling the player's movement and actions in a 2D platformer game.
/// </summary>
public class PlayerController : MonoBehaviour
{
    public enum JumpState
    {
        Grounded,
        Jumping,
        Falling,
        Landing
    }
    private JumpState jumpState = JumpState.Grounded;
    
    public float speed = 5.0f;
    public float jumpForce = 5.0f;

    public float grapplingHookRange = 10.0f;

    public float ropeLength = 0.0f;

    private Hook grappedHook = null;

    private float checkRadius = 0.2f;


    public enum PlayerState
    {
        Normal,
        Grappling,
        Climbing
    }
    private PlayerState playerState = PlayerState.Normal;


    public LineRenderer ropeRenderer; // LineRenderer for the rope


    public KeyCode keyJump = KeyCode.Space;
    public KeyCode keyLeft = KeyCode.Q;
    public KeyCode keyRight = KeyCode.D;
    public KeyCode keyGrapplingHook = KeyCode.E;

    private Collider2D collider;

    public Rigidbody2D rb;

    public LayerMask platformLayer;


    public DistanceJoint2D ropeJoint;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
        platformLayer = LayerMask.GetMask("Platform");
        collider = rb.GetComponent<Collider2D>();
        ropeJoint = gameObject.GetComponent<DistanceJoint2D>();

        // create the LineRenderer for the grappling hook
        ropeRenderer = gameObject.AddComponent<LineRenderer>();
        ropeRenderer.startWidth = 0.05f; // Set the width of the rope
        ropeRenderer.endWidth = 0.05f;
        ropeRenderer.positionCount = 2; // We only need two points: player and hook point
        ropeRenderer.enabled = false; // Initially disable the rope
        ropeRenderer.material = new Material(Shader.Find("Sprites/Default")); // Simple material
        ropeRenderer.startColor = Color.gray; // Set the rope color
        ropeRenderer.endColor = Color.gray;

        ropeJoint.enabled = false;

    }



    void Update() {
        ComputeJump();
        ComputeMovement();
        ComputeGrapplingHook();

        UpdateRope();

    }

    void UpdateRope() {
        if (grappedHook != null) {
            ropeRenderer.enabled = true;
            // Update the position of the rope endpoints
            ropeRenderer.SetPosition(0, transform.position); // Player's position
            ropeRenderer.SetPosition(1, grappedHook.transform.position); // Hook point position
        } else {
            ropeRenderer.enabled = false;
        }
    }


    void ComputeGrapplingHook() {
        // Input to hook the grappling hook
        if (Input.GetKeyDown(keyGrapplingHook)) {
            if (grappedHook != null) {
                DetachGrappleHook();
            } else {
                Hook[] hooks = FindObjectsOfType<Hook>();
                Hook closestHook = null;
                float closestDistance = grapplingHookRange;
                foreach (Hook hook in hooks) {
                    float distance = Vector2.Distance(transform.position, hook.transform.position);
                    if (distance < closestDistance) {
                        closestHook = hook;
                        closestDistance = distance;
                    }
                }
                if (closestHook != null) {
                    AttachGrappleHook(closestHook);
                }
            }
        }        

    }



    void ComputeJump() {

        float playerHeight = collider.bounds.size.y;
        float playerFeet = transform.position.y - playerHeight / 2;
        bool isGrounded = Physics2D.OverlapCircle(new Vector2(transform.position.x, playerFeet), checkRadius, platformLayer);

        
        if (isGrounded && jumpState == JumpState.Falling && rb.velocity.y < 0) {
            jumpState = JumpState.Landing;
            rb.velocity = new Vector2(rb.velocity.x, 0);
        } else if (isGrounded) {
            jumpState = JumpState.Grounded;
        } else if (rb.velocity.y > 0) {
            jumpState = JumpState.Jumping;
        } else if (rb.velocity.y < 0) {
            jumpState = JumpState.Falling;
        }



        if (Input.GetKeyDown(keyJump) && jumpState == JumpState.Grounded) {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void ComputeMovement() {

        // Handle "Normal Movement"
        float playerWidth = collider.bounds.size.x;
        float playerHeight = collider.bounds.size.y;
        
        bool isHittingPlatformOnRight = Physics2D.OverlapBox(transform.position + Vector3.right * playerWidth / 2, new Vector2(0.1f, playerHeight - 0.1f), 0, platformLayer);
        bool isHittingPlatformOnLeft = Physics2D.OverlapBox(transform.position + Vector3.left * playerWidth / 2, new Vector2(0.1f, playerHeight - 0.1f), 0, platformLayer);
        
        float horizontalInput = 
            Input.GetKey(keyLeft) && !isHittingPlatformOnLeft ? -1 : 
            Input.GetKey(keyRight) && !isHittingPlatformOnRight ? 1 : 0;
            

        

        switch (playerState) {
            case PlayerState.Normal:
                ComputeNormalMovement(horizontalInput);
                break;
            case PlayerState.Grappling:
                if(jumpState == JumpState.Grounded) ComputeNormalMovement(horizontalInput);
                else ComputeGrapplingHookMovement(horizontalInput);
                break;
            case PlayerState.Climbing:
                break;
        }

    }

    void AttachGrappleHook(Hook hook) {
        playerState = PlayerState.Grappling;
        grappedHook = hook;
        ropeLength = Vector2.Distance(transform.position, hook.transform.position);

        ropeJoint.connectedAnchor = hook.transform.position;
        ropeJoint.enabled = true;
        ropeJoint.distance = ropeLength;
        

    }

    void DetachGrappleHook() {
        playerState = PlayerState.Normal;
        ropeLength = 0;
        grappedHook = null;
        
        ropeJoint.enabled = false;
        ropeJoint.connectedBody = null;
    }


    void ComputeGrapplingHookMovement(float horizontalInput) {
        Debug.Log("Grappling Hook Movement");
        if(grappedHook == null ) {
            return;
        }


        // // Use 2D distance joint
        // Vector2 playerPosition = transform.position;
        // Vector2 hookPosition = grappedHook.transform.position;
        // Vector2 direction = (hookPosition - playerPosition).normalized;
        // Vector2 perpendicular = new Vector2(direction.y, -direction.x);

        // float horizontalVelocity = horizontalInput * speed;

        // // add force
        // // rb.AddForce(perpendicular * horizontalVelocity * 0.5f);

        // Update the distance of the rope
        // ropeLength = Vector2.Distance(playerPosition, hookPosition);
        // ropeJoint.distance = ropeLength;

        




        


        
   



        

        






    }

    void ComputeNormalMovement(float horizontalInput) {
        Debug.Log("Normal Movement");
        float playerHeight = collider.bounds.size.y;


        // Get the platform the player is standing on
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, playerHeight / 2 + 0.1f, platformLayer);
        bool slipping = false;
        if (hit.collider != null) {
            slipping = hit.collider.GetComponent<Platform>().splippableSurface;
        }
        

        // If the player is slipping, apply a force to the player to make it slide
        if (slipping) {
            rb.AddForce(Vector2.right * horizontalInput * speed * 0.5f);
        } else {
            rb.velocity = new Vector2(horizontalInput * speed, rb.velocity.y);
        }

    }
}
