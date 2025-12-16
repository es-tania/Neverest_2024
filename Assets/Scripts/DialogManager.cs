using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogManager : MonoBehaviour
{
    public GameObject player;
    public GameObject dialogCanvas;
    private bool dialogActive = false;


    public Dialogs[] dialogs;
    void Start()
    {
        dialogCanvas.SetActive(false);

        if(player == null) {
            player = GameObject.Find("Player");
        }
    }


    public bool IsDialogActive() {
        return dialogActive;
    }

    public void OnLevelStart() {


        if(dialogs.Length == 0) {
            return;
        }
        player.SetActive(true);
        dialogCanvas.SetActive(true);

        StartDialog(0);


       

    }



    public void StartDialog(int index) {
        dialogCanvas.SetActive(true);
        dialogs[index].StartDialog();
        dialogActive = true;
    }

    public void OnDialogEnd() {
        dialogCanvas.SetActive(false);
        dialogActive = false;
    }

    void Update()
    {
        
    }
}
