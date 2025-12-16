using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherChanger : MonoBehaviour
{


    public GameObject player;
    private BoxCollider collider;
    private Collider playerCollider;

    private ControlledCollider controlledCollider;
    private GroundedCharacterController groundedCharacterController;


    public enum WindDirection { Left, Right, Bottom, Up, None };

    public float windForce = 0.1f;

    public WindDirection windDirection = WindDirection.Left;

    public bool isWindActive = false;

    private bool isInWeatherChanger = false;

    private WindTrail windTrails;

    // Start is called before the first frame update
    void Start()
    {

        
        if(player == null){
            player = GameObject.Find("Player");
        }

        if(player != null) {
            playerCollider = player.GetComponent<CapsuleCollider>();
            groundedCharacterController = player.GetComponent<GroundedCharacterController>();
            controlledCollider = groundedCharacterController.GetControlledCollider();
        }


        collider = GetComponent<BoxCollider>();
        collider.isTrigger = true;

        if(windTrails == null) windTrails = FindObjectOfType<WindTrail>();
        
        
    }

    void ChangeWeather() {
        if(windTrails == null) return;
        //windTrails.RotateTopLeft();
        isWindActive = true;

        if(windDirection == WindDirection.Left) {
            windTrails.RotateTopRight();
        } else if(windDirection == WindDirection.Right) {
            windTrails.RotateTopLeft();
        } else {

        }
        
    }

    void ResetWeather() {
        if(windTrails == null) return;
        windTrails.StopWindTrail();
        isWindActive = false;
    }


    // Update is called once per frame
    void Update()
    {
        if(player == null) return;

        // check collision 
        if(playerCollider.bounds.Intersects(collider.bounds)) {
            if(!isInWeatherChanger) {
                isInWeatherChanger = true;
                ChangeWeather();
            }
        } else {
            if(isInWeatherChanger) {
                isInWeatherChanger = false;
                ResetWeather();
            }
            
        }


        if(isWindActive) {
            switch(windDirection) {
                case WindDirection.Left:
                    controlledCollider.SetPosition(controlledCollider.GetPosition() + new Vector3(-windForce * Time.deltaTime, 0, 0));
                    break;
                case WindDirection.Right:
                    controlledCollider.SetPosition(controlledCollider.GetPosition() + new Vector3(windForce * Time.deltaTime, 0, 0));
                    break;
                default:
                    break;

            }
        }
    }
}
