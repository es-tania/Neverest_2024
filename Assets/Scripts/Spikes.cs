using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Spikes : MonoBehaviour
{

    public GameObject player;
    public float fallSpeed = 4f;
    private bool isFalling = false;
    public CheckpointManager checkpointManager;
    private Vector3 initialPosition;
    private SpriteRenderer spriteRenderer;

    public ParticleSystem particles;

    public AudioSource spikeSound;


    public bool reappeared = false;
    public bool startTimer = false;
    public float reappearTime = 3f;
    private long lastHitTimestamp = 0;
    private BoxCollider collider;

    void Start()
    {

        if(player == null){
            player = GameObject.Find("Player");
        }

        if(checkpointManager == null){
            checkpointManager = FindObjectOfType<CheckpointManager>();
        }

        initialPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        collider = GetComponent<BoxCollider>();
        
        if(spikeSound != null){
            spikeSound.volume = 1f;
        }
    }

    // on collision 
    void OnCollisionEnter(Collision collision) {
        if(collision.gameObject == player){
            
            OnPlayerHit();
            
        }
    }

    void Update()
    {

        // check if reappear
        if(!reappeared && startTimer && System.DateTimeOffset.Now.ToUnixTimeMilliseconds() - lastHitTimestamp > reappearTime * 1000) {
            reappeared = true;
            startTimer = false;
        }

        if(reappeared){
            // spriteRenderer.enabled = true;
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1);
            collider.enabled = true;
            reappeared = false;

        }

        // Check if the player transform is under the spikes transform (x collide and y is less)
        if(!isFalling) {
            if(player.transform.position.x > transform.position.x - 0.5f && player.transform.position.x < transform.position.x + 0.5f && player.transform.position.y < transform.position.y){
                OnPlayerUnder();
            }
        }


        if(isFalling) {
            transform.position = new Vector3(transform.position.x, transform.position.y - fallSpeed * Time.deltaTime, transform.position.z);
            // If the spikes are under the player (based on y) call OnRestart();
            if(player.transform.position.y > transform.position.y + transform.localScale.y / 2){
                OnSpikeExplode();
            }
        }

        // if(particles != null){
        //     particles.transform.position = transform.position;
        // }


        
    }
    
    void OnSpikeExplode() {
        isFalling = false;
        // make alpha of the sprite 0
        // spriteRenderer.enabled = false;
        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0);

        collider.enabled = false;
        lastHitTimestamp = System.DateTimeOffset.Now.ToUnixTimeMilliseconds();
        startTimer = true;

        if(spikeSound != null){
            spikeSound.Play();
        }

       if(particles != null){
            particles.Play();
            StartCoroutine(WaitAndReset(2));
        } else {
            transform.position = initialPosition;
        }

    }

    IEnumerator WaitAndReset(long time = 1) {
        yield return new WaitForSeconds(time);
        transform.position = initialPosition;
    }


    void OnPlayerHit() {
        checkpointManager.GoToLastValidateCheckpoint();
        OnSpikeExplode();
    }

    void OnPlayerUnder() {
        if(!isFalling){
            isFalling = true;
        }

    }
    
}
