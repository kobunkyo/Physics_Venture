using TMPro;
using UnityEngine;

public class DayPanel : MonoBehaviour
{
    public TMP_Text dateText;
    public TMP_Text timeText;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        dateText.text = "Day " + GameManager.DaysCounter.ToString();
        timeText.text = (GameManager.ActivityLeft == 2) ? "Morning" : (GameManager.ActivityLeft == 1) ? "Afternoon" : "Evening";
    }
}
