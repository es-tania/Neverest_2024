using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersistentStatistics : MonoBehaviour
{

    // public int totalOxygen = 540;
    // public int oxygen = 240;
    // private float mentalHealth = 0.5f;
    // public int money = 10000;

    public GameObject mentalHealthUI;
    public GameObject oxygenUI;
    public GameObject moneyUI;


    private RectTransform mentalHealthUITransform;
    private RectTransform mentalHealthUIHandlerTransform;

    private TMPro.TextMeshProUGUI moneyText;

    private TMPro.TextMeshProUGUI oxygenText;


    public static void IncrementOxygen(int increment) {
        if(GetOxygen() <= 0) {
            PlayerPrefs.SetInt("oxygen", 0);
        } else {
            PlayerPrefs.SetInt("oxygen", GetOxygen() + increment);
        }
    }

    public static void IncrementMoney(int increment) {
        PlayerPrefs.SetInt("money", GetMoney() + increment);
    }

    public static void IncrementMentalHealth(float increment) {
        //mentalHealth += increment;
        if(GetMentalHealth() <= 0) {
            PlayerPrefs.SetFloat("mentalHealth", 0);
        } else if(GetMentalHealth() >= 1) {
            PlayerPrefs.SetFloat("mentalHealth", 1);
        } else {
            PlayerPrefs.SetFloat("mentalHealth", GetMentalHealth() + increment);
        }
    }

    public static void ResetO2() {
        PlayerPrefs.SetInt("oxygen", DEFAULT_O2);
    }

    // DEFAULT O2 Constant
    public static int DEFAULT_O2 = 30;

    public static float GetMentalHealth() {
        return PlayerPrefs.GetFloat("mentalHealth", 0.5f);
    }

    public static int GetOxygen() {
        return PlayerPrefs.GetInt("oxygen", DEFAULT_O2);
    }

    public static int GetMoney() {
        return PlayerPrefs.GetInt("money", 10_000);
    }


    public static void ResetStats() {
        PlayerPrefs.DeleteKey("oxygen");
        PlayerPrefs.DeleteKey("money");
        PlayerPrefs.DeleteKey("mentalHealth");
    }

    // Start is called before the first frame update
    void Start()
    {

        // Get current Scene nale
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if(sceneName == "TutorialScene") {
            PlayerPrefs.DeleteAll();
        }

  

        
        if(mentalHealthUI != null) {
            mentalHealthUITransform = mentalHealthUI.GetComponent<RectTransform>();
            mentalHealthUIHandlerTransform = mentalHealthUI.transform.Find("Handler").GetComponent<RectTransform>();
        }

        if(moneyUI != null) {
            moneyText = moneyUI.transform.Find("MoneyText").GetComponent<TMPro.TextMeshProUGUI>();
        }

        if(oxygenUI != null) {
            oxygenText = oxygenUI.transform.Find("OxygenText").GetComponent<TMPro.TextMeshProUGUI>();
        }

        
    }


    void UpdateMentalHealthUI() {

        float mentalHealthUIWidth = mentalHealthUITransform.rect.width;
        float mentalHealthUIHandlerWidth = mentalHealthUIHandlerTransform.rect.width;

        // set the X of mentalHealthHandler inside the mentalHealthUI (0 is totally on left, 0.5 is in the cender an 1 is on the right) (And keep the size of the handler)
        mentalHealthUIHandlerTransform.position = 
        new Vector3(
            (mentalHealthUITransform.position.x + mentalHealthUIWidth * GetMentalHealth()/* - mentalHealthUIHandlerWidth / 2*/)-(mentalHealthUIWidth/2), 
            mentalHealthUIHandlerTransform.position.y, 
            mentalHealthUIHandlerTransform.position.z
            );
        

    }

    private string FormatTime(int seconds) {
        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;
        // If the remaining seconds are less than 10, add a 0 before the number
        string remainingSecondsString = remainingSeconds < 10 ? "0" + remainingSeconds : remainingSeconds.ToString();
        return minutes + ":" + remainingSecondsString;
    }

    private string FormatMoney(int money) {
        string moneyString = money.ToString();
        string formattedMoney = "";
        for(int i = 0; i < moneyString.Length; i++) {
            if(i != 0 && i % 3 == 0) {
                formattedMoney = " " + formattedMoney;
            }
            formattedMoney = moneyString[moneyString.Length - 1 - i] + formattedMoney;
        }
        return formattedMoney;
    }




    void FixedUpdate() {
        if(mentalHealthUI != null) {
            UpdateMentalHealthUI();
        }

        if(moneyUI != null) {
            moneyText.text = FormatMoney(GetMoney());
        }

        if(oxygenUI != null) {
            oxygenText.text = FormatTime(GetOxygen());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
