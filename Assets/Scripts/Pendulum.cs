using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Pendulum : MonoBehaviour
{
    public Transform pivot;         // The point where the pendulum is attached.
    public float length = 5f;       // Length of the pendulum's arm.
    public float gravity = 9.81f;   // Gravity constant.
    public float initialAngle = 30f; // Initial displacement in degrees.
    public float damping = 0.995f;  // Damping factor for slowing the pendulum over time.

    public float angle;            // Current angle of the pendulum.
    private float angleVelocity;    // Current angular velocity.
    private float angleAcceleration; // Current angular acceleration.

    public  Rigidbody rb;

    public ControlledCollider m_ControlledCollider;

    void Start()
    {
        if(pivot != null) SetPivot(pivot);
        // Convert initial angle from degrees to radians.
        //angle = Mathf.Deg2Rad * initialAngle;

        rb = GetComponent<Rigidbody>();

        m_ControlledCollider = GetComponent<GroundedCharacterController>().GetControlledCollider();
    }

    void Update()
    {
        if(pivot == null) return;


        // Calculate angular acceleration based on gravity and pendulum length.
        angleAcceleration = (-gravity / length) * Mathf.Sin(angle);
        
        // Update angular velocity and angle based on physics formulas.
        angleVelocity += angleAcceleration * Time.deltaTime;
        angle += angleVelocity * Time.deltaTime;
        
        // Apply damping to gradually slow down the pendulum.
        angleVelocity *= damping;

        // Update the position of the pendulum in the 2D plane (X and Y).
        Vector3 position = new Vector3(Mathf.Sin(angle) * length, -Mathf.Cos(angle) * length, 0);

        m_ControlledCollider.SetPosition(pivot.position + position);

        //var velocity = new Vector2(Mathf.Sin(angle) * length, -Mathf.Cos(angle) * length);
        //m_ControlledCollider.SetVelocity(velocity);
        

        // all 4 seconds, apply a force to the pendulum
        // if (Time.time % 10 < 0.1f)
        // {
        //     ApplyForce(new Vector3(Random.Range(-10f, 10f), Random.Range(-10f, 10f), 0));
        // }
    }


    public void SetPivot(Transform newPivot)
    {
        pivot = newPivot;

        if(newPivot == null) return;
        // calculate the angle and distance between the new pivot and the pendulum
        Vector3 direction = newPivot.position - transform.position;
        angle = Mathf.Atan2(direction.x, -direction.y);
        length = direction.magnitude;

    }
}