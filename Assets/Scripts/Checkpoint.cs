using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    bool isValidate = false;
    public int checkpointNumber;
    public GameObject player;
    public SpriteRenderer spriteRenderer;

    public CheckpointManager checkpointManager;

    public GameObject displayInteractable = null;

    public AudioClip audioClip = null;
    private bool audioClipPlayed = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if(player == null) {
            player = GameObject.Find("Player");
        }

        if(checkpointNumber == 0) {
            ValidateCheckpoint();
        } else {
            UnvalidateCheckpoint();
        }


        if(checkpointManager == null) {
            checkpointManager = FindObjectOfType<CheckpointManager>();
        }

        if(displayInteractable != null) {
            displayInteractable.SetActive(false);
        }
        

    }



    public void ValidateCheckpoint() {
        isValidate = true;
        var current_a = spriteRenderer.color.a;
        spriteRenderer.color = Color.green;
        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b,     current_a);    
    }


    public bool IsValidate() {
        return isValidate;
    }

    public void UnvalidateCheckpoint() {
        isValidate = false;
        var current_a = spriteRenderer.color.a;

        spriteRenderer.color = Color.red;
        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b,    current_a);
    }

    

    void Update()
    {
        if(player == null) return;
        // When the player is in the checkpoint, validate it
        if(Vector3.Distance(player.transform.position, transform.position) < 1) {

            if(!audioClipPlayed &&audioClip != null) {
                AudioSource.PlayClipAtPoint(audioClip, transform.position);
                audioClipPlayed = true;
            }


            if(checkpointManager != null && checkpointNumber == checkpointManager.GetLastCheckpointNumber()) {
                if(displayInteractable != null) {
                    displayInteractable.SetActive(true);
                }
                
                // Check if E is pressed
                if(Input.GetKeyDown(KeyCode.E)) {

                    ValidateCheckpoint();
                }

            } else {
                CheckpointManager.SaveCheckpoint(checkpointNumber);
                ValidateCheckpoint();
        
            }
        } else {
            if(displayInteractable != null) {
                displayInteractable.SetActive(false);
            }
        }
    }
    
}
