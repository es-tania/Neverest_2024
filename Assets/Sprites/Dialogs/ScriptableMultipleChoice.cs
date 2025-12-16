using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ScriptableObject to create a ScriptableDialog
[CreateAssetMenu(fileName = "ScriptableChoice", menuName = "ScriptableObjects/ScriptableMultipleChoice", order = 1)]
public class ScriptableMultipleChoice : ScriptableObject
{
    public string multipleChoiceSentence;
    public ScriptableChoice[] choices;
    public Sprite backgroundImage;
}

