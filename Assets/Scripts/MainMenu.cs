using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public GameObject newGameButton;
    public GameObject continueButton;
    public GameObject optionButton;
    public GameObject quitButton;
    private LevelTransition_ levelTransition;

    public GameObject optionPanel;

    // Start is called before the first frame update
    void Start()
    {   
        levelTransition =  GameObject.FindObjectOfType<LevelTransition_>();

        
        optionPanel.SetActive(false);

        // On click
        newGameButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(NewGame);
        if(CheckpointManager.IsNeverStarted()) {
            continueButton.GetComponent<MenuButton>().disabled = true;
        } else {
            continueButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ContinueGame);
        }


        optionButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(OptionGame);

        quitButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ExitGame);
        
    }

    IEnumerator LoadNewGame() {



        levelTransition.fadeInTransition();
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("TutorialScene");
    }
    
    void NewGame() {
        CheckpointManager.ResetSave();
        StartCoroutine(LoadNewGame());

        AudioSource audioSource = GetComponent<AudioSource>();
        if(audioSource != null) {
            while(audioSource.volume > 0) {
                audioSource.volume -= Time.deltaTime;
            }
        }
    
    }

    void ContinueGame() {
        CheckpointManager.GoToSavedCheckpoint();
    }

    void ExitGame()
    {
        Application.Quit();
    }

    void OptionGame()
    {
        MenuButton menuButton = optionButton.GetComponent<MenuButton>();
        if(menuButton.GetSelected()) {
            menuButton.SetSelected(false);
            optionPanel.SetActive(false);
        } else {
            menuButton.SetSelected(true);
            optionPanel.SetActive(true);
        }
    }

    void Update()
    {
        
    }
}
