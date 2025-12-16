using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class CutsceneManager : MonoBehaviour
{


    public GameObject player;

    public GameObject UICanvas;
    public GameObject cutsceneCanvas;
    public VideoPlayer videoPlayer;
    public Cutscene[] cutscenes;

    public DialogManager dialogManager;

    private bool isFirstCutscene = true;

    public bool firstCutSceneOnStart = true;


    private bool isPlaying = false;

    public delegate void OnEndCutscene();
    public event OnEndCutscene onEndCutscene;

    void Start()
    {   
        if(UICanvas == null) {
            UICanvas = GameObject.Find("UICanvas");
        }
        if(cutscenes.Length == 0) {
            return;
        }
        cutsceneCanvas.SetActive(false);
        //StartCoroutine(WaitAndStartCutscene(0));

        if(firstCutSceneOnStart) {
            StartCutscene(0, true);
        }
        
        if(player == null) {
            player = GameObject.Find("Player");
        }
    }


    public IEnumerator WaitAndStartCutscene(int index, float waitTime = 1) {
        LevelTransition_ levelTransition = FindObjectOfType<LevelTransition_>();

        if(levelTransition != null) {
            levelTransition.fadeInTransition();
        }
        yield return new WaitForSeconds(waitTime);
        StartCutscene(index, true);


    }

    public void StartCutscene(int index, bool fading = false) {
        if(fading) {
            LevelTransition_ levelTransition = FindObjectOfType<LevelTransition_>();
            if(levelTransition != null) {
                levelTransition.fadeOutTransition();
            }
        }

 

        cutsceneCanvas.SetActive(true);
        player.SetActive(false);
        videoPlayer.clip = cutscenes[index].videoClip;
        videoPlayer.Play();
        isPlaying = true;


    }
    

    IEnumerator WaitAndEndCutscene(float waitTime) {
        yield return new WaitForSeconds(waitTime);
         if(UICanvas != null) {
            UICanvas.SetActive(true);
        }
    
        player.SetActive(true);
        videoPlayer.Stop();
        isPlaying = false;
        cutsceneCanvas.SetActive(false);
        LevelTransition_ levelTransition = FindObjectOfType<LevelTransition_>();
        if(levelTransition != null) {
            // wait 1 second before fading out
            StartCoroutine(levelTransition.WaitAndFadeOut(1));
        }

        if(isFirstCutscene) {
            isFirstCutscene = false;
            dialogManager.OnLevelStart();
        } 
        if(onEndCutscene != null) {
            onEndCutscene();
        }
    }

    void OnCutsceneEnd() {

        LevelTransition_ levelTransition = FindObjectOfType<LevelTransition_>();
        if(levelTransition != null) {
            levelTransition.fadeInTransition();
        }
        // wait 1 second 
        StartCoroutine(WaitAndEndCutscene(1));

       

  
        
    
    }
    

    void Update()
    {
        // On SPACE key press, skip the cutscene
        if(isPlaying && Input.GetKeyDown(KeyCode.Space)) {
            OnCutsceneEnd();
        }



        // Check if the video is finished


        if(isPlaying && (long)videoPlayer.frame == (long)videoPlayer.frameCount-1) {
            OnCutsceneEnd();
        }



        
    }
}
