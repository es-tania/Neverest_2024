using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ScriptableObject to create a ScriptableDialog
[CreateAssetMenu(fileName = "ScriptableChoice", menuName = "ScriptableObjects/ScriptableChoice", order = 1)]
public class ScriptableChoice : ScriptableObject
{
    public string choiceSentence;

    public string choiseTitle;
    public int oxygenConsequence;
    public int moneyConsequence;
    public float mentalHealthConsequence;
    public bool isGameOver = false;

    public Sprite icon;


    public enum ConsequenceType {
        OXYGEN,
        MONEY,
        MENTAL_HEALTH,
        NONE
    }


    

    public int ConsequenceTypeIconNumber(ConsequenceType consequenceType) {
        // absolute valor of money
        if(consequenceType == ConsequenceType.MONEY) {
            var moneyConsequenceAbs = Mathf.Abs(moneyConsequence);
            if(moneyConsequenceAbs > 0 && moneyConsequenceAbs <= 100) {
                return 1;
            } else if(moneyConsequenceAbs > 100 && moneyConsequenceAbs <= 200) {
                return 2;
            } else if(moneyConsequenceAbs > 200) {
                return 3;
            }
        }


        // absolute valor of oxygen
        if(consequenceType == ConsequenceType.OXYGEN) {
            var oxygenConsequenceAbs = Mathf.Abs(oxygenConsequence);
            if(oxygenConsequenceAbs > 0 && oxygenConsequenceAbs <= 60) {
                return 1;
            } else if(oxygenConsequenceAbs > 60 && oxygenConsequenceAbs <= 120) {
                return 2;
            } else if(oxygenConsequenceAbs > 120) {
                return 3;
            }
        }

        // absolute valor of mental health
        if(consequenceType == ConsequenceType.MENTAL_HEALTH) {

            var mentalHealthConsequenceAbs = Mathf.Abs(mentalHealthConsequence);
            mentalHealthConsequenceAbs -= 0.01f;

            if(mentalHealthConsequenceAbs > 0 && mentalHealthConsequenceAbs <= 0.1) {
                return 1;
            } else if(mentalHealthConsequenceAbs > 0.1 && mentalHealthConsequenceAbs <= 0.2) {
                return 2;
            } else if(mentalHealthConsequenceAbs > 0.2) {
                return 3;
            }   
        }

        return 0;
    } 

    public List<ConsequenceType> GetConsequenceTypes() {
        List<ConsequenceType> consequenceTypes = new List<ConsequenceType>();
        if(oxygenConsequence != 0) {
            consequenceTypes.Add(ConsequenceType.OXYGEN);
        }
        if(moneyConsequence != 0) {
            consequenceTypes.Add(ConsequenceType.MONEY);
        }
        if(mentalHealthConsequence != 0) {
            consequenceTypes.Add(ConsequenceType.MENTAL_HEALTH);
        }
        return consequenceTypes;
    }

    public int ConsequenceTypeCount() {
        return GetConsequenceTypes().Count;
    }

    public bool HaveConsequenceType(ConsequenceType consequenceType) {
        switch(consequenceType) {
            case ConsequenceType.OXYGEN:
                return oxygenConsequence != 0;
            case ConsequenceType.MONEY:
                return moneyConsequence != 0;
            case ConsequenceType.MENTAL_HEALTH:
                return mentalHealthConsequence != 0;
            default:
                return false;
        }
    }

}

