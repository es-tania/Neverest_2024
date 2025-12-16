using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OxygenConsStart : MonoBehaviour
{
    public GameObject oxygenConsumeStarts;

    public GameObject player;
    public bool off = false;
    // last timestamp
    private float lastTimestamp;
    void Start()
    {

        if(player == null) {
            player = GameObject.Find("Player");
        }

        oxygenConsumeStarts = this.gameObject;
        lastTimestamp = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if(off) {
            return;
        }



        
        // Check if the player is on the RIGHT of the oxygenConsumeStarts
        if(player.transform.position.x > oxygenConsumeStarts.transform.position.x) {
            // tick every second
            if(Time.time - lastTimestamp > 1) {
                // decrement oxygen
                PersistentStatistics.IncrementOxygen(-1);
                lastTimestamp = Time.time;
            }
            
        } 
        
    }
}
