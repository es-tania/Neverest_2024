using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingGuy : MonoBehaviour
{
    public GameObject player;
    public CapsuleCollider playerCollider;
    public BoxCollider fallingGuyCollider;

    public GameObject interactPopUp;
    public bool isFalling = false;
    public Transform defaultPosition = null;
    public float falllingSpeed = 1;

    public AudioClip audioClip;

    void Start()
    {
        if(player == null) {
            player = GameObject.Find("Player");
        }
        // copy the initial position
        defaultPosition = new GameObject().transform;
        defaultPosition.position = this.transform.position;
        defaultPosition.rotation = this.transform.rotation;
        playerCollider = player.GetComponent<CapsuleCollider>();
        fallingGuyCollider = this.GetComponent<BoxCollider>();

        interactPopUp.SetActive(false);
    }


    public void ResetFallingGuy() {
        isFalling = false;
        this.transform.position = defaultPosition.position;
        this.transform.rotation = defaultPosition.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        

        if(playerCollider.bounds.Intersects(fallingGuyCollider.bounds)) {
            interactPopUp.SetActive(true);
            if(Input.GetKeyDown(KeyCode.E)) {
                if(!isFalling) {
                    isFalling = true;
                    // get oxygen
                    PersistentStatistics.IncrementOxygen(15);
                    PersistentStatistics.IncrementMentalHealth(-0.1f);
                    interactPopUp.SetActive(false);
                    if(audioClip != null) {
                        AudioSource.PlayClipAtPoint(audioClip, this.transform.position);
                    }
                    // Z became -4
                    this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, -4);
                }                
            }
        } else {
            interactPopUp.SetActive(false);
        }

        if(isFalling) {
            // fallinf
            this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y - falllingSpeed * Time.deltaTime, this.transform.position.z);
            // rotating
            this.transform.Rotate(0, 0, falllingSpeed*5 * Time.deltaTime);
        }


        
    }
}
