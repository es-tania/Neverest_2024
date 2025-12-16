using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ScriptableObject to create a ScriptableDialog
[CreateAssetMenu(fileName = "ScriptableDialog", menuName = "ScriptableObjects/ScriptableDialog", order = 1)]
public class ScriptableDialog : ScriptableObject
{
    public ScriptableCharacterDialog[] character;
    
    public string[] sentence;    
}

