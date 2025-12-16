using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;




public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {

    public bool disabled;

    private TMPro.TextMeshProUGUI text;

    private bool selected = false;

    void Start() {
        text = GetComponentInChildren<TMPro.TextMeshProUGUI>();

        if(disabled) {
            text.color = Color.gray;
        }

    }

    public bool GetSelected() {
        return selected;
    }
    public void SetSelected(bool selected) {
        this.selected = selected;
        if(selected) {
            text.color = Color.white;
        } else {
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(selected) return;
        if(disabled) return;
        text.color = Color.white;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if(selected) return;
        if(disabled) return;
        text.color = Color.black;
    }
  
}
