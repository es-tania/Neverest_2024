using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ScriptableObject to create a ScriptableDialog
[CreateAssetMenu(fileName = "ScriptableDialog", menuName = "ScriptableObjects/ScriptableCharacterDialog", order = 1)]
public class ScriptableCharacterDialog : ScriptableObject
{
    public string characterName;
    public Sprite characterSprite;
}

