using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrapplingHook : MonoBehaviour
{
    public KeyCode key = KeyCode.E;

    public float range = 10f;


    private List<Hook> hooks = new List<Hook>();

    // private Rigidbody rb;

    // private LineRenderer line;

    private GrappleHook grappleHook;

    private Collider collider;
    private SpringJoint joint;
    private Rigidbody rb;   
    private Hook currentGrapple = null;
    
    private bool isFallingAfterGrapple = false;


    private ControlledCollider controlledCollider;
    void Start()
    {

        grappleHook = GetComponent<GrappleHook>();
        joint = GetComponent<SpringJoint>();
        collider = GetComponent<CapsuleCollider>();
        rb = GetComponent<Rigidbody>();
        controlledCollider = GetComponent<GroundedCharacterController>().GetControlledCollider();

        // rb = player.GetComponent<Rigidbody>();

        // line = GetComponent<LineRenderer>();
        // line.startColor = Color.gray;
        // line.endColor = Color.gray;

        //DisableGrapple();

        foreach (Hook h in FindObjectsOfType<Hook>())
        {
            hooks.Add(h);
        }
    }


    void DisableGrapple() {
        currentGrapple = null;
        // line.enabled = false;

        //grappleHook.enabled = false;

        // Remove the joint component from the player
        // joint.enabled = false;


        grappleHook.UnGrapple();

        isFallingAfterGrapple = true;


    }


    void EnableGrapple(Hook hook) {
        
        currentGrapple = hook;
        // line.enabled = true;

        // Add a joint component to the player
        // joint.enabled = true;

        // joint.autoConfigureConnectedAnchor = false;
        // joint.anchor = Vector3.zero;
        // joint.connectedAnchor = new Vector3(2, 6, 0);
        // joint.spring =70;
        // joint.damper = 2;

        // rb.drag = 0.2f;
        // rb.angularDrag = 0.05f;

        
        //grappleHook.enabled = true;


        // create a RaycastHit from the hook


        float distance = Vector3.Distance(transform.position, hook.transform.position);
        grappleHook.GrappleTo(hook, distance);
        

            
    }

    void FixedUpdate()
    {
        // if (currentGrapple != null) {
        //     line.SetPosition(0, player.transform.position);
        //     line.SetPosition(1, currentGrapple.transform.position);
        // }
    }

    Hook GetHookInRange() {
        // Get the closest Hook

        Hook closestHook = null;
        float minDistance = range;

        foreach(Hook hook in hooks) {
            float distance = Vector3.Distance(transform.position, hook.transform.position);
            if(distance < minDistance) {
                minDistance = distance;
                closestHook = hook;
            }
        }
        return closestHook;

    }

    void OnCollisionEnter(Collision collision) {
        if(currentGrapple != null) {
            ResetVelocity();
        }
        if(isFallingAfterGrapple) {
            isFallingAfterGrapple = false;
            ResetVelocity();
        }
    }

    void ResetVelocity() {
    
        //Debug.Log("Collided with something");
        controlledCollider.SetVelocity(Vector3.zero);
        controlledCollider.SetPosition(transform.position);

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        

        // Button to shoot hook
        if (Input.GetKeyDown(key))
        {

            // If currently grappling, disable grapple
            if(currentGrapple != null) {
                // Debug.Log("Disabling grapple");
                DisableGrapple();
                return;
            }


            // Debug.Log("Trying to shoot hook");

            // Check if there is a hook in range
            Hook targetHook = GetHookInRange();
            if(targetHook != null) {
                // Debug.Log("Hook in range found : " + targetHook.name);
                EnableGrapple(targetHook);
            }
            
            
            
        }
        
    }
}
