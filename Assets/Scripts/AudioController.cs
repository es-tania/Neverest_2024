using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    public GameObject cutsceneCanvas;

    public GameObject player;

    private GroundedCharacterController groundedCharacterController;

    private AbilityModuleManager abilityModuleManager;

    [Range(0f, 1f)]
    public float volume;
    
    [Range(0.1f, 2.5f)]
    public float pitch;

    public AudioSource source;
    public AudioSource runningSong;

    public AudioSource jumpingSong;

    public AudioSource climbingSong;

    public AudioSource slidingSong;

    public AudioSource dialogSong;

    public AudioSource grapplerSong;

    void Awake()
    {
        if(source == null) {
            source = GetComponent<AudioSource>();
            if(source == null) {
                gameObject.AddComponent<AudioSource>();
                source = GetComponent<AudioSource>();
            }
        }

        if(player == null) {
            player = GameObject.Find("Player");
        }

        groundedCharacterController = player.GetComponent<GroundedCharacterController>();
        abilityModuleManager = player.GetComponent<AbilityModuleManager>();

        groundedCharacterController.OnRun += PlayRunningSong;
        groundedCharacterController.OffRun += StopRunningSong;
        groundedCharacterController.OnJump += PlayJumpingSong;
        groundedCharacterController.OnClimb += PlayClimbingSong;
        groundedCharacterController.OnSlide += PlaySlidingSong;
        groundedCharacterController.OffSlide += StopSlidingSong;

        volume = 0.3f;
        pitch = 1f;
    }

    // Start is called before the first frame update
    void Start()
    {
        if(source == null) return;
        source.volume = volume;
        source.pitch = pitch;

        climbingSong.volume = volume * 0.97f;
        climbingSong.pitch = source.pitch * 1.1f;        
    }

    // Update is called once per frame
    void Update()
    {
                if(cutsceneCanvas == null) return;
        // Background music
        if((!source.isPlaying && (!cutsceneCanvas.active) || cutsceneCanvas == null)){
            source.Play();
        }

        // DEBUG RUNNING SONG
        if(runningSong.isPlaying){
            //Debug.Log("RUNNING SONG IS PLAYING");
        }
        else{
            //Debug.Log("RUNNING SONG IS NOT PLAYING");
        }
    }

    public void PlayAndPause()
    {
        if(source == null) return;
        if(!source.isPlaying)
        {
            source.Play();
        }
        else
        {
            source.Pause();
        }
    }

    public void PlayRunningSong(){
        if(runningSong == null) return;
        if(!runningSong.isPlaying){
            runningSong.Play();
        }
    }

    public void PlayJumpingSong(){
        if(jumpingSong == null) return;
        jumpingSong.Play();
        
    }

    public void PlayClimbingSong(){
        if(climbingSong == null) return;

        climbingSong.Play();
    }

    public void StopRunningSong()
    {   
        if(runningSong == null) return;
        if(runningSong.isPlaying){
            runningSong.Pause();
        }
    }

    public void PlayDialogSong(){
        if(cutsceneCanvas != null && cutsceneCanvas.active) return;
        if(dialogSong == null) return;
        dialogSong.Play();
    }

    public void StopDialogSong(){
        if(dialogSong == null) return;
        dialogSong.Pause();
    }

    public void PlaySlidingSong(){
        if(slidingSong == null) return;
        if(!slidingSong.isPlaying){
            slidingSong.Play();
        }
    }

    public void StopSlidingSong(){
        if(slidingSong == null) return;
        if(slidingSong.isPlaying){
            slidingSong.Pause();
        }
    }

    public void PlayGrapplerSong(){
        if(grapplerSong == null) return;
        grapplerSong.Play();
    }
}