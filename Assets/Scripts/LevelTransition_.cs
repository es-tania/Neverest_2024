using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTransition_ : MonoBehaviour
{

    public Animator transition;
    public Canvas canvas;


    void Start()
    {
        
        transition = GetComponent<Animator>();
        canvas = GetComponent<Canvas>();

        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        if(canvasGroup != null) {
            canvasGroup.alpha = 1;
        }

        fadeOutTransition();

    }

    public void LoadNextLevel() {
        //StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 1));
    }


    public void fadeOutTransition() {
        StartCoroutine(fadeOut());
        canvas.sortingOrder = 1;

    }

    // method WaitAndFadeOut
    public IEnumerator WaitAndFadeOut(float waitTime) {
        yield return new WaitForSeconds(waitTime);
        StartCoroutine(fadeOut());
        canvas.sortingOrder = 1;
    }

    public void fadeInTransition() {
        canvas.sortingOrder = 4;
        StartCoroutine(fadeIn());
    }

    public IEnumerator WaitAndFadeIn(float waitTime) {
        yield return new WaitForSeconds(waitTime);
        canvas.sortingOrder = 4;

        StartCoroutine(fadeIn());
    }


    public IEnumerator FadeInAndWait(float waitTime) {
        StartCoroutine(fadeIn());
        yield return new WaitForSeconds(waitTime);
    }


    public IEnumerator fadeOut() {
        transition.SetBool("faded", true);

        yield return new WaitForSeconds(1);
    }

    public IEnumerator fadeIn() {
        transition.SetBool("faded", false);

        yield return new WaitForSeconds(1);
    }

    IEnumerator LoadLevel(int levelIndex) {
        //transition.SetTrigger("Start");
        transition.SetBool("faded", true);

        yield return new WaitForSeconds(1);

        // SceneManager.LoadScene(levelIndex);
    }
}
