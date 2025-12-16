using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MultipleChoicePlayer : MonoBehaviour
{
    public GameObject multipleChoice;
    public GameObject choices;

    private PlayerInput playerInput;
    public Sprite dollar;
    public Sprite oxygen;
    public Sprite mentalHealth;


    public Image backgroundColor;
    public Image backgroundImage;
    public Image choiceBackgroundImage;

    public GameObject sentence;

    public bool isPlaying = false;

    // event on end of multiple choice
    public delegate void OnEndMultipleChoice(ScriptableChoice scriptableChoice);
    public event OnEndMultipleChoice onEndMultipleChoice;



    public Sprite SpriteByType(ScriptableChoice.ConsequenceType consequenceType) {
        if(consequenceType == ScriptableChoice.ConsequenceType.MONEY) {
            return dollar;
        } else if(consequenceType == ScriptableChoice.ConsequenceType.OXYGEN) {
            return oxygen;
        } else if(consequenceType == ScriptableChoice.ConsequenceType.MENTAL_HEALTH) {
            return mentalHealth;
        } else {
            return null;
        }
    }
    public void Start()
    {
        if(multipleChoice == null) {
            GameObject multipleChoice = GameObject.Find("MultipleChoice");
        }
        /*
        if(multipleChoice != null) {
            multipleChoice.SetActive(false);
            
        }
        */

        playerInput = FindObjectOfType<PlayerInput>();
    }

    public void ApplyConsequences(ScriptableChoice scriptableChoice, PersistentStatistics persistentStatistics) {
            
        if(persistentStatistics == null) {
            Debug.LogError("No PersistentStatistics found in the scene");
            return;
        }
        PersistentStatistics.IncrementOxygen(scriptableChoice.oxygenConsequence);
        PersistentStatistics.IncrementMoney(scriptableChoice.moneyConsequence);
        PersistentStatistics.IncrementMentalHealth(scriptableChoice.mentalHealthConsequence);

        isPlaying = false;
        
        if(onEndMultipleChoice != null) {
            if(playerInput != null) playerInput.enabled = true;
            onEndMultipleChoice(scriptableChoice);
            onEndMultipleChoice = null;
        }
        // wait 1 second before hiding the multiple choice
        StartCoroutine(WaitAndHideMultipleChoice(1));
        //multipleChoice.SetActive(false);
    }

    public IEnumerator WaitAndHideMultipleChoice(float waitTime) {
        yield return new WaitForSeconds(waitTime);
        multipleChoice.SetActive(false);
    }

    // static function to play a multiple choice
    public void PlayMultipleChoice(ScriptableMultipleChoice scriptableMultipleChoice)
    {


        if(scriptableMultipleChoice.backgroundImage) {
            backgroundImage.color = new Color(backgroundColor.color.r, backgroundColor.color.g, backgroundColor.color.b, 1);

            backgroundImage.sprite = scriptableMultipleChoice.backgroundImage;
            // Set the alpha of the backgroundcolor image to 1
            choiceBackgroundImage.color = new Color(backgroundColor.color.r, backgroundColor.color.g, backgroundColor.color.b, 1);

            backgroundColor.color = new Color(backgroundColor.color.r, backgroundColor.color.g, backgroundColor.color.b, 1);
        } else {
            // Set the alpha of the backgroundcolor image to 0
            backgroundColor.color = new Color(backgroundColor.color.r, backgroundColor.color.g, backgroundColor.color.b, 0);
            backgroundImage.color = new Color(backgroundColor.color.r, backgroundColor.color.g, backgroundColor.color.b, 0);
            choiceBackgroundImage.color = new Color(backgroundColor.color.r, backgroundColor.color.g, backgroundColor.color.b, 0);
        }

        if(playerInput != null) playerInput.enabled = false;
        isPlaying = true;
        var persistentStatistics = FindObjectOfType<PersistentStatistics>();
        if(persistentStatistics == null) {
            Debug.LogError("No PersistentStatistics found in the scene");
            return;
        }



        if(multipleChoice == null) {
            multipleChoice = GameObject.Find("MultipleChoice");
            if(multipleChoice == null) {
                Debug.LogError("No MultipleChoice found in the scene");
                return;
            }
        }

        multipleChoice.SetActive(true);


        // Get "Choices" GameObject from the MultipleChoice GameObject (in children and subchildren)
        if(choices == null) {
            var choices = multipleChoice.transform.Find("Choices");
            if(choices == null) {
                Debug.LogError("No Choices found in the MultipleChoice GameObject");
                return;
            }
        }


        // Get "Sentence" GameObject from the MultipleChoice GameObject (in children and subchildren)
        if(sentence == null) {
            var sentence = multipleChoice.transform.Find("Sentence");
            if(sentence == null) {
                Debug.LogError("No Sentence found in the MultipleChoice GameObject");
                return;
            }
        }

        sentence.GetComponent<TMPro.TextMeshProUGUI>().text = scriptableMultipleChoice.multipleChoiceSentence;

        int i = 1;
        foreach (ScriptableChoice scriptableChoice in scriptableMultipleChoice.choices)
        {
            var choice = choices.transform.Find("Choice" + i);
            if(choice == null) {
                Debug.LogError("No Choice" + i + " found in the Choices GameObject");
                continue;
            }

            // Get button of choice
            var button = choice.GetComponent<UnityEngine.UI.Button>();
            if(button == null) {
                Debug.LogError("No Button found in the Choice" + i + " GameObject");
                continue;
            }


            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => {
                ApplyConsequences(scriptableChoice, persistentStatistics);
            });

            // Set the choice text in "Title" GameObject in TMPro.TextMeshProUGUI
            if(scriptableChoice.choiseTitle != null) {
                var title = choice.transform.Find("Title");
                if(title != null) {
                    var text = title.GetComponent<TMPro.TextMeshProUGUI>();
                    if(text != null) {
                        text.text = scriptableChoice.choiseTitle;
                    }
                }
            }

            if(scriptableChoice.icon != null) {
                var icon = choice.transform.Find("Icon");
                if(icon != null) {
                    var image = icon.GetComponent<UnityEngine.UI.Image>();
                    if(image != null) {
                        image.sprite = scriptableChoice.icon;
                    }
                }
            }

            if(scriptableChoice.choiceSentence != null) {
                var sentence = choice.transform.Find("Description");
                if(sentence != null) {
                    var text = sentence.GetComponent<TMPro.TextMeshProUGUI>();
                    if(text != null) {
                        text.text = scriptableChoice.choiceSentence;
                    }
                }
            }


            var consequences = choice.transform.Find("Consequences");
            var consequencesTypes = scriptableChoice.GetConsequenceTypes();
            for(int j = 1; j <=2; j++) {
                ScriptableChoice.ConsequenceType currentConsequenceType = ScriptableChoice.ConsequenceType.NONE;

                if(consequencesTypes.Count > j-1) {
                    currentConsequenceType = consequencesTypes[j-1];
                }

                
                for(int k = 1; k <= 3; k++) {
                   var consequenceGameObject = consequences.transform.Find("Consequences" + j + "_" +k).gameObject;

                   if(consequenceGameObject != null) {
                        if(currentConsequenceType == ScriptableChoice.ConsequenceType.NONE) {
                            consequenceGameObject.gameObject.SetActive(false);
                        } else {
                            int consequenceTypeIconNumber = scriptableChoice.ConsequenceTypeIconNumber(currentConsequenceType);

                            if(consequenceTypeIconNumber != k) {
                                consequenceGameObject.gameObject.SetActive(false);
                            } else {
                                consequenceGameObject.gameObject.SetActive(true);
                                Sprite spriteType = SpriteByType(currentConsequenceType);

                              
                                // Change the source image of all Image component of all children of the consequenceGameObject
                                foreach (Transform child in consequenceGameObject.transform)
                                {
                                    var image = child.GetComponent<UnityEngine.UI.Image>();
                                    if(image != null) {
                                        image.sprite = spriteType;
                                    }
                                }
                            }
                        }
                   }
                }

            }

    
            i++;
        }
    }

}
