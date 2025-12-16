using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathPoint : MonoBehaviour
{

    public GameObject player;
    public BoxCollider boxCollider;


    void Awake()
    {
        
        if(player == null) {
            player = GameObject.Find("Player");
        }
        boxCollider = GetComponent<BoxCollider>();
        if(boxCollider == null) {
            boxCollider = gameObject.AddComponent<BoxCollider>();
        }

    }

    // Update is called once per frame
    public bool IsCollideWithPlayer() {
        if(player == null) return false;
        // Distance between the player collider and the  collider
        CapsuleCollider playerCollider = player.GetComponent<CapsuleCollider>();
        //float closestPointOfColliderFromPlayer 
        if(playerCollider == null) return false;


        
        float distance = Vector3.Distance(boxCollider.ClosestPoint(playerCollider.transform.position), playerCollider.ClosestPoint(boxCollider.transform.position));
        return distance < 0.5;

    }
}
