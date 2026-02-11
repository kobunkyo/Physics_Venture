using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestScoring : MonoBehaviour
{
    public TMP_Text scoringText;
    public Image scoreImage;
    private float result_scoring = 100f;
    private float sumTime = 0f;
    private bool isScoring = false;
    public DialogueManager manager;
    void Start()
    {
        scoringText.text = "...";
    }

    void Update()
    {
        if (isScoring)
        {
            float smoothing = sumTime / 10f;
            scoreImage.fillAmount = result_scoring / 100f * smoothing;

            if(sumTime >= 10f)
            {
                if(result_scoring > 90f)
                {
                    scoringText.text = "Excelent!";
                }
                else if(result_scoring > 70)
                {
                    scoringText.text = "Great!";
                }
                else if(result_scoring > 20)
                {
                    scoringText.text = "Good!";
                }
                else
                {
                    scoringText.text = "Bad!";
                }
                isScoring = false;
            }
            sumTime += Time.deltaTime;
        }
    }

    public void startScoring(int repetition)
    {
        scoringText.text = "...";
        result_scoring = 100f - (Math.Min(10, Math.Max(0, repetition - 2)) * 8.5f);
        sumTime = 0f;
        isScoring = true;
    }

    public void stopScoring()
    {
        if (isScoring)
        {
            sumTime = 10f;
        }
        else
        {
            gameObject.SetActive(false);
            GameManager.LoadFileData();
            
            if(GameManager.questData.result != null)
            {
                if(GameManager.questData.result.add_achived_event != null)
                {
                    foreach(string achivement in GameManager.questData.result.add_achived_event)
                    {
                        GameManager.AddAchievedEvent(achivement);
                    }
                }
                if(GameManager.questData.result.remove_achived_event != null)
                {
                    foreach(string achivement in GameManager.questData.result.remove_achived_event)
                    {
                        GameManager.RemoveAchievedEvent(achivement);
                    }
                }
                if(GameManager.questData.result.play_dialogue != null)
                {
                    if (manager == null) return;
                    GameManager.SetHUDLoaded(true);
                    TextAsset jsonFile = Resources.Load<TextAsset>(GameManager.questData.result.play_dialogue);
                    DialogueData data = JsonUtility.FromJson<DialogueData>(jsonFile.text);

                    manager.StartDialogue(data);
                }
            }
        }
    }
}
