using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Bubble : MonoBehaviour
{
    
    public GameObject player;
    public bool isSingleBubble = true;
    public string bubbleText;
    public DialogManager dialogManager;

    public GameObject bubbleCanvas;
    // Text mesh pro
    public TMPro.TextMeshProUGUI bubbleTextMesh;

    public float activationDistance = 7f;

    void Start() {
        bubbleTextMesh.text = bubbleText;
      if(dialogManager == null) {
            dialogManager = FindObjectOfType<DialogManager>();
        }
        bubbleCanvas.SetActive(false);

        if(player == null) {
            player = GameObject.Find("Player");
        }
        
    }

    void Update() {
  
        if(dialogManager == null) {
            return;
        }
        
        if(Vector3.Distance(player.transform.position, transform.position) < activationDistance && !dialogManager.IsDialogActive()) {
            bubbleCanvas.SetActive(true);
        } else {
            
            bubbleCanvas.SetActive(false);
        }
        
    }
}
