using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{

    private List<Checkpoint> checkpoints;
    private int currentCheckpoint = 0;
    public GameObject player;
    private List<DeathPoint> deathPoints;
    private bool isLevelEnd = false;



    public ScriptableMultipleChoice airlinesChoice; 
    public ScriptableMultipleChoice sherpaChoice;


    public static string GetSavedScene() {
        return PlayerPrefs.GetString("savedScene", "TutorialScene");
    }

    public static void SaveScene(string sceneName) {
        PlayerPrefs.SetString("savedScene", sceneName);
    }

    public static void SaveCheckpoint(int checkpointNumber) {
        PlayerPrefs.SetInt("savedCheckpoint", checkpointNumber);
    }

    public static int GetSavedCheckpoint() {
        return PlayerPrefs.GetInt("savedCheckpoint", 0);
    }

    public static void ResetSave() {
        PlayerPrefs.DeleteKey("savedScene");
        PlayerPrefs.DeleteKey("savedCheckpoint");
    }

    public static void GoToSavedCheckpoint() {
        var sceneName = GetSavedScene();
        PlayerPrefs.SetInt("isLoading", 1);
        SceneManager.LoadScene(sceneName);
    }

    public static bool IsNeverStarted() {
        return GetSavedCheckpoint() == 0 && GetSavedScene() == "TutorialScene";
    }
    

    void Start()
    {

        if(player == null) {
            player = GameObject.Find("Player");
        }


        checkpoints = new List<Checkpoint>();
        foreach (Checkpoint checkpoint in FindObjectsOfType<Checkpoint>()) {
            checkpoints.Add(checkpoint);
        }

        checkpoints.Sort((a, b) => a.checkpointNumber.CompareTo(b.checkpointNumber));
        


        deathPoints = new List<DeathPoint>();
        foreach (DeathPoint deathPoint in FindObjectsOfType<DeathPoint>()) {
            deathPoints.Add(deathPoint);
        }
        //Debug.Log("deathPoints: " + deathPoints.Count);


        if(PlayerPrefs.GetInt("isLoading", 0) == 1) {
            GoToCheckpoint(GetSavedCheckpoint());
            PlayerPrefs.SetInt("isLoading", 0);
        }

        // player teleport to the first checkpoint
        // stay on ground
        //var startPoint = StartLevelCheckpoint();
        // only X and Y
        //player.transform.position = new Vector3(startPoint.transform.position.x, startPoint.transform.position.y, player.transform.position.z);

        var sceneName = SceneManager.GetActiveScene().name;
        if(sceneName == "Level1_real") {
            OnLevel1Start();
        }

    }


    public void OnLevel1Start() {
        // Play choice Airline
        Debug.Log("OnLevel1Start");
        var multipleChoicePlayer = FindObjectOfType<MultipleChoicePlayer>();
        multipleChoicePlayer.PlayMultipleChoice(sherpaChoice);
        var playerInput = FindObjectOfType<PlayerInput>();
        playerInput.enabled = false;

        multipleChoicePlayer.onEndMultipleChoice += (scriptableChoice) => {
            Debug.Log("End of multiple choice" + scriptableChoice);
            playerInput.enabled = true;
        };
        
    }


    public int GetLastCheckpointNumber() {
        return checkpoints[checkpoints.Count - 1].checkpointNumber;
    }

    Checkpoint StartLevelCheckpoint() {
        return checkpoints[0];
    }

    Checkpoint LastValidateCheckpoint() {
        // The most advanced checkpoint where  IsValidate is True
        Checkpoint lastValidateCheckpoint = null;
        foreach (Checkpoint checkpoint in checkpoints) {
            if(checkpoint.IsValidate()) {
                lastValidateCheckpoint = checkpoint;
            }
        }
        return lastValidateCheckpoint;

    }

    public void GoToCheckpoint(int checkpointNumber) {
        foreach (Checkpoint checkpoint in checkpoints) {
            if(checkpoint.checkpointNumber == checkpointNumber) {
                player.transform.position = checkpoint.transform.position;
            }
        }
    }

    public void GoToLastValidateCheckpoint() {
        Checkpoint lastValidateCheckpoint = LastValidateCheckpoint();

        var sceneName = SceneManager.GetActiveScene().name;
        if(sceneName == "Level3" && lastValidateCheckpoint.checkpointNumber == 14) {
            PersistentStatistics.ResetO2();
            // Get ALL FallingGuy
            var fallingGuys = FindObjectsOfType<FallingGuy>();
            foreach (FallingGuy fallingGuy in fallingGuys) {
                fallingGuy.ResetFallingGuy();
            }
        }

        if(lastValidateCheckpoint != null) {
            player.transform.position = lastValidateCheckpoint.transform.position;
        }
    }



    void OnLevelEnd() {

        // Stopping the music at the end of the level
        AudioController audioController = FindObjectOfType<AudioController>();
        if(audioController != null) {
            audioController.enabled = false;
            audioController.source.Stop();
            audioController.source.enabled = false;
        }

        if(player != null) {
            player.SetActive(false);
        }

        
        LevelTransition_ levelTransition = FindObjectOfType<LevelTransition_>();
        if(levelTransition != null) {
            // levelTransition.LoadNextLevel();
        }

        // Get the current active scene
        var sceneName = SceneManager.GetActiveScene().name;
        if(sceneName == "TutorialScene") {
            // Play cinematic 1 end of tutorial
            var cutsceneManager = FindObjectOfType<CutsceneManager>();
            if(cutsceneManager != null) {
                StartCoroutine(cutsceneManager.WaitAndStartCutscene(1));
                // cutsceneManager.WaitAndStartCutscene(1);
                cutsceneManager.onEndCutscene += () => {


                    // Play choice Airline
                    var multipleChoicePlayer = FindObjectOfType<MultipleChoicePlayer>();
                    multipleChoicePlayer.PlayMultipleChoice(airlinesChoice);
                    multipleChoicePlayer.onEndMultipleChoice += (scriptableChoice) => {

                        // Play cinematic 2 (departure on plane)
                        StartCoroutine(cutsceneManager.WaitAndStartCutscene(2));
                        cutsceneManager.onEndCutscene += () => {
                            // Go to scene LEVEL_DEBUG
                            SaveScene("Level1_real");
                            SaveCheckpoint(0);
                            SceneManager.LoadScene("Level1_real");
                        };
                    };

                };
            }
        }
        if(sceneName == "Level1_real") {
            // Play cinematic 3 (arrival on island)
            var cutsceneManager = FindObjectOfType<CutsceneManager>();
            if(cutsceneManager != null) {
                StartCoroutine(cutsceneManager.WaitAndStartCutscene(0));
                cutsceneManager.onEndCutscene += () => {
                    // Go to scene LEVEL_DEBUG
                    SaveScene("Level2");
                    SaveCheckpoint(0);
                    SceneManager.LoadScene("Level2");
                };
            }
        }

        if(sceneName == "Level2") {
            // Play cinematic 4 (arrival on island)
            var cutsceneManager = FindObjectOfType<CutsceneManager>();
            if(cutsceneManager != null) {
                StartCoroutine(cutsceneManager.WaitAndStartCutscene(0));
                cutsceneManager.onEndCutscene += () => {
                    // Go to scene LEVEL_DEBUG
                    SaveScene("Level3");
                    SaveCheckpoint(0);
                    SceneManager.LoadScene("Level3");
                };
            }
        }

        if(sceneName == "Level3") {
            PersistentStatistics.IncrementMentalHealth(0.1f);
            var mentalHealth = PersistentStatistics.GetMentalHealth();
            var endCutscene = 1;
            if(mentalHealth >= 0.5f) {
                endCutscene = 0;
            }
            // Find OxygenConsStart
            var oxygenConsStart = FindObjectOfType<OxygenConsStart>();
            if(oxygenConsStart != null) {
                oxygenConsStart.off = true;
            }

            var cutsceneManager = FindObjectOfType<CutsceneManager>();
            if(cutsceneManager != null) {
                StartCoroutine(cutsceneManager.WaitAndStartCutscene(endCutscene));
                cutsceneManager.onEndCutscene += () => {
                    SaveScene("TutorialScene");
                    SaveCheckpoint(0);
                    SceneManager.LoadScene("MainMenu");
                };
            }
            
        }

    }







    // Update is called once per frame
    void Update()
    {

        if(PersistentStatistics.GetOxygen() <= 0) {
            GoToLastValidateCheckpoint();
        }

        // if player collide a death point, go to the last validate checkpoint
        foreach (DeathPoint deathPoint in deathPoints) {
            if(deathPoint.IsCollideWithPlayer()) {

                
                GoToLastValidateCheckpoint();
            }
        }
        if(checkpoints.Count == 0) {
            return;
        }
        var lastCheckPointOfLevel = checkpoints[checkpoints.Count - 1];
        if(lastCheckPointOfLevel.IsValidate() && !isLevelEnd) {
            OnLevelEnd();
            isLevelEnd = true;
        }
        
    }
}
