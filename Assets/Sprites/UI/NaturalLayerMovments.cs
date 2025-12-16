using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NaturalLayerMovments : MonoBehaviour
{
    // Each layers have 1 image as child
    public GameObject[] layers;
    public float[] speeds;


    void Start() {
        // For each layers
        for(int i = 0; i < layers.Length; i++) {
            // Duplicate the first child of the layer
            GameObject originalChild = layers[i].transform.GetChild(0).gameObject;
            GameObject newChild = Instantiate(originalChild, layers[i].transform);
            newChild.GetComponent<UnityEngine.UI.Image>().sprite = originalChild.GetComponent<UnityEngine.UI.Image>().sprite;
            newChild.transform.position = new Vector3(originalChild.transform.position.x - originalChild.GetComponent<UnityEngine.UI.Image>().rectTransform.rect.width, originalChild.transform.position.y, originalChild.transform.position.z);
        }
    }

    void FixedUpdate() {

        // Loop through each layer
        for(int i = 0; i < layers.Length; i++) {
            
            // Make the layer move from left to right
            layers[i].transform.position = new Vector3(layers[i].transform.position.x + speeds[i], layers[i].transform.position.y, layers[i].transform.position.z);


            // If the layer is out of the screen
            if(layers[i].transform.position.x > layers[i].transform.GetChild(0).GetComponent<UnityEngine.UI.Image>().rectTransform.rect.width*1.5) {
                layers[i].transform.position = new Vector3(layers[i].transform.position.x - layers[i].transform.GetChild(0).GetComponent<UnityEngine.UI.Image>().rectTransform.rect.width, layers[i].transform.position.y, layers[i].transform.position.z);
            }



            
        }

    }
}
