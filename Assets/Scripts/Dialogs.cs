using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
// TMpro
using TMPro;
public class Dialogs : MonoBehaviour
{

    public Image characterImage;
    public TextMeshProUGUI characterText;
    public GameObject dialogPanelUi;
    public GameObject playerGameObject;
    public ScriptableDialog dialog;
    public bool onStart = true;
    public bool moveDuringDialog = false;

    public AudioController audioController;

    private PlayerInput playerInput;
    private int index = 0;
    private bool isDialogFinished = false;

    public bool skipeable = true;
    public GameObject triggerObject;
    public GameObject triggerStopObject;


    public DialogManager dialogManager;

    // Start is called before the first frame update
    void Start() {
        dialogPanelUi.SetActive(false);

        if(playerGameObject == null) {
            playerGameObject = GameObject.Find("Player");
        }

        playerInput = playerGameObject.GetComponent<PlayerInput>();
        

        if(dialogManager == null) {
            dialogManager = FindObjectOfType<DialogManager>();
        }

        if(audioController == null) {
            audioController = FindObjectOfType<AudioController>();
        }

        if(onStart) {
            StartDialog();
        }

                

        // Debug.Log(characterImage.sprite);
        // Debug.Log(dialog.character[index]);
    }
 

    public void StartDialog() {
        dialogPanelUi.SetActive(true);
        if(!moveDuringDialog) {
            playerInput.enabled = false;
        }
        NextDialog();
        // characterImage.sprite = dialog.character[index].characterSprite;
        // characterText.text = dialog.character[index].characterName + " : " + dialog.sentence[index];
    }

     void NextDialog() {
        if(audioController != null) {
            audioController.PlayDialogSong();
        }
        if(index < dialog.character.Length) {
            characterImage.sprite = dialog.character[index].characterSprite;
            characterText.text = dialog.character[index].characterName + " : " + dialog.sentence[index];

            index++;
        } else {
            OnEndDialog();
        }   

    }

    void OnEndDialog() {
        if(!moveDuringDialog) {
            playerInput.enabled = true;
        }

        dialogPanelUi.SetActive(false);
        isDialogFinished = true;
        dialogManager.OnDialogEnd();


    }


    // Update is called once per frame
    void Update()
    {
        // On SPACE key pressed
        if(skipeable && Input.GetKeyDown(KeyCode.Space) && !isDialogFinished) {
            NextDialog();
        }
        
    }
}
