using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class WindTrail : MonoBehaviour
{

    public GameObject particlesParent;
    private ParticleSystem[] particles;

    private float initialRotation;
    public float targetRotation;
    private float rotationSpeed = 0.1f;

    private  UnityEngine.ParticleSystem.MinMaxCurve initialSpeed;
    public UnityEngine.ParticleSystem.MinMaxCurve targetSpeed;
    private float speedChangeSpeed = 1f;


    private float alphaSpeed = 0.05f;

    void Start()
    {

        particles = particlesParent.GetComponentsInChildren<ParticleSystem>();

        initialRotation = particlesParent.transform.rotation.z;
        targetRotation = initialRotation;

        initialSpeed = particles[0].velocityOverLifetime.x;
        targetSpeed = initialSpeed;
        StopWindTrail();
        
    }

    void Update() {

        if(targetRotation != initialRotation) {
            particlesParent.transform.rotation = Quaternion.Slerp(particlesParent.transform.rotation, Quaternion.Euler(0, 0, targetRotation), rotationSpeed * Time.deltaTime);
            initialRotation = particlesParent.transform.rotation.z;
        }

        if(targetSpeed.constant != initialSpeed.constant) {
            foreach (ParticleSystem particle in particles) {
                var velocity = particle.velocityOverLifetime;
                // use DeltaTime to make the change smooth
                velocity.x = Mathf.Lerp(velocity.x.constant, targetSpeed.constant, speedChangeSpeed * Time.deltaTime);
            }
            initialSpeed = particles[0].velocityOverLifetime.x;
        }


        ///Debug.Log(GetCurrentAlpha());
        if(GetCurrentAlpha() < 0 || GetCurrentAlpha() > 1) {
            CancelInvoke();
        }
    }


    public void RotateTopLeft() {
        SetTrailSpeed(4f);
        RotateTrails(-45f);
        AlphaTo1();

    }

    public void RotateTopRight() {
        SetTrailSpeed(4f);

        RotateTrails(45f);
        AlphaTo1();

    }

    public void RotateTop() {
        SetTrailSpeed(3.5f);
        
        RotateTrails(-90f);
        AlphaTo1();

    }

    void RotateTrails(float targetAngle) {
        targetRotation = targetAngle;
        AlphaTo1();

    }

    public void StopWindTrail() {
        //Debug.Log("StopWindTrail: " + initialRotation + " " + initialSpeed.constant);
        RotateTrails(-90f);
        SetTrailSpeed(0f);

        AlphaTo0();
    }

    void AlphaTo0() {
        /*
        foreach (ParticleSystem particle in particles) {
            var colorOverLifetime = particle.colorOverLifetime;

            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(new Color(1, 1, 1, 0));
        }
        */
        ReduceAlpha();
        CancelInvoke();
        InvokeRepeating("ReduceAlpha", 0.0f, 0.1f);
    }

    void AlphaTo1() {
        // Behave like a setInterval in Javascript
        /*
        foreach (ParticleSystem particle in particles) {
            var colorOverLifetime = particle.colorOverLifetime;
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(new Color(1, 1, 1, 1));
        }*/
        IncreaseAlpha();
        CancelInvoke();
        InvokeRepeating("IncreaseAlpha", 0.0f, 0.1f);

    }


    float GetCurrentAlpha() {
        return particles[0].colorOverLifetime.color.color.a;
    }

    void ReduceAlpha() {
        foreach (ParticleSystem particle in particles) {
            var colorOverLifetime = particle.colorOverLifetime;
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(new Color(1, 1, 1, GetCurrentAlpha()-alphaSpeed));
        }

    }
    void IncreaseAlpha() {
        foreach (ParticleSystem particle in particles) {
            var colorOverLifetime = particle.colorOverLifetime;
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(new Color(1, 1, 1, GetCurrentAlpha()+alphaSpeed));
        }

    }

    public void SetTrailSpeed(float speed) {
        if(speed < 3.48) {
            speed = 3.48f;
        }

        targetSpeed = speed;
        
    }
}
