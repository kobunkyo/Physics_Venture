using System.Linq;
using TMPro;
using UnityEngine;

public class QuestLine : MonoBehaviour
{
    public string title;
    public string[] event_list;
    private TMP_Text text;
    public int quest_index = -1;

    void Start()
    {
        text = GetComponent<TMP_Text>();
        text.text = "";
    }

    void Update()
    {
        bool quest_clear = true;
        foreach(string @event in GameManager.AchievedEvents)
        {
            if (event_list.Contains(@event))
            {
                quest_clear = false;
                break;
            }
        }

        if (quest_clear)
        {
            text.text = "";
        }
        else
        {
            text.text = title;
        }
    }
}
