using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundCavern : MonoBehaviour
{


    public GameObject player;
    public GameObject cavernHitboxParent;
    public GameObject backgroundCanvas = null;
    public GameObject imageToScrollXOnMovement;

    // Start is called before the first frame update
    void Start()
    {
        if(player == null) {
            player = GameObject.Find("Player");
        }
        if(cavernHitboxParent == null) {
            cavernHitboxParent = GameObject.Find("CavernHitboxParent");
            // cavernHitBoxParent z is the same as the player z
            cavernHitboxParent.transform.position = new Vector3(cavernHitboxParent.transform.position.x, cavernHitboxParent.transform.position.y, player.transform.position.z-3);
        }

        if(backgroundCanvas != null) {
            backgroundCanvas.SetActive(false);
        }
        
    }

    void Update()
    {
        // Check if one of the children of the cavernHitboxParent is colliding with the player
        if(cavernHitboxParent == null) return;
        bool isIn = false;
        foreach(Transform child in cavernHitboxParent.transform) {
            var childCollider = child.GetComponent<BoxCollider>();
            var playerCollider = player.GetComponent<CapsuleCollider>();

            if(childCollider.bounds.Intersects(playerCollider.bounds)) {
                isIn = true;
                break;
            }            
        }

        if(isIn) {
            backgroundCanvas.SetActive(true);
        } else {
            backgroundCanvas.SetActive(false);
        }
        
    }
}
