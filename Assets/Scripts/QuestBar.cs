using TMPro;
using UnityEngine;

public class QuestBar : MonoBehaviour
{
    public string questTitleText;
    public bool? questCompleted;
    public TMP_Text questTitle;
    public Checkbox questCheckbox;
    private Color Red = new Color(0.7411f, 0.2f, 0.149f);
    private Color Green = new Color(0.188f, 0.556f, 0.168f);
    private Color Gray = new Color(0.341f, 0.341f, 0.341f);

    void Update()
    {
        questTitle.text = questTitleText;
        questCheckbox.SetState(questCompleted);
        questTitle.color = questCompleted == true ? Green : (questCompleted == false ? Red : Gray);
        if(questTitleText == "")
        {
            questCheckbox.gameObject.SetActive(false);
        }
    }
}
