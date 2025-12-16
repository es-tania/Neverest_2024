using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TipsManager : MonoBehaviour
{

    public GameObject tipsCanvas;
    public GameObject player;
    public Image image;
    public TMPro.TextMeshProUGUI tipText;
    
    // All tips
    private List<Tip> tips = new List<Tip>();

    // Start is called before the first frame update
    void Start()
    {
        // Hide the tips canvas
        tipsCanvas.SetActive(false);
        
        // Find Tips components in the scene
        Tip[] tips_ = FindObjectsOfType<Tip>();
        foreach (Tip tip in tips_)
        {
            tips.Add(tip);
        }


    }



    void Update()
    {
        // Check if reach a tip
        //Debug.Log("Checking tips" + tips);
        foreach (Tip tip in tips)
        {

            if (Vector3.Distance(player.transform.position, tip.transform.position) < 2.5f)
            {
                // Show the tip

                if(tip.openTip)
                {
                    // if pass on the right of the tip, active it 
                    if (player.transform.position.x > tip.transform.position.x)
                    {
                        tipsCanvas.SetActive(true);
                        //image.sprite = tip.tipSprite;
                        tipText.text = tip.stringTip;
                        //Debug.Log("Tip display " + tip.stringTip);

                    }
                } 
                
                //Debug.Log("Player position: " + player.transform.position.x);
                //Debug.Log("Tip position: " + tip.transform.position.x);
                //Debug.Log("Tip position: " + tip.openTip);
                
                if (player.transform.position.x < tip.transform.position.x && tip.openTip)
                {
                    tipsCanvas.SetActive(false);
                }
                

                if(!tip.openTip) {

                    tipsCanvas.SetActive(false);
                }

    
                
            }
        }

    }
}
