using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Platform class is responsible for controlling the platform's behavior in a 2D platformer game for the player to interact with.
/// </summary>
public class Platform : MonoBehaviour
{

    public bool splippableSurface = false;
    void Start()
    {
        if (gameObject.layer != LayerMask.NameToLayer("Platform")) {
            gameObject.layer = LayerMask.NameToLayer("Platform");
        }        
    }

    void Update()
    {
        
    }
}
