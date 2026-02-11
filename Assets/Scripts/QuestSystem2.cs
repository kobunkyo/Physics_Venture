using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestSystem2 : QuestSystem
{
    public Transform anchorPoint;
    private float direction = 0f;
    void Update()
    {
        if (questManager.isStarted)
        {
            if(Math.Abs(direction) > 0.01f) anchorPoint.rotation = Quaternion.Euler(0f, 0f, -Math.Sign(direction) * 15f * (playDurationBuffer / playDuration) / (float)Math.PI);

            ObjectContainer.SetActive(false);
            CheckQuestCompletion();
            playDurationBuffer += Time.deltaTime; 

            if(playDurationBuffer >= playDuration + 2f)
            {
                questManager.isStarted = false;
                playButton.SetState(false);
                quests[0].questCompleted = null;
                quests[1].questCompleted = null;
                quests[2].questCompleted = null;
                playDurationBuffer = 0f;
                anchorPoint.rotation = Quaternion.Euler(0f, 0f, 0f);
                if (isCompleated)
                {
                    Debug.Log("Quest Completed!");
                    scoringPanel.gameObject.SetActive(true);
                    scoringPanel.startScoring(repertition);
                }
                else
                {
                    repertition++;
                }
            }
        }
        else
        {
            anchorPoint.rotation = Quaternion.Euler(0f, 0f, 0f);
            ObjectContainer.SetActive(true);
            playDurationBuffer = 0f;
        }
        UpdateMeteric();
    }
    
    public override void ResetQuest(bool clearAll = false)
    {
        base.ResetQuest(clearAll);
        direction = 0f;
    }

    void CheckQuestCompletion()
    {
        if(GameManager.questData?.quest_list != null)
        {
            int completed = 0;
            int i = 0;
            foreach (var quest in GameManager.questData.quest_list)
            {
                switch (quest.condition.type)
                {
                    case "direction":
                        if (EvaluateCondition(direction, quest.condition.@operator, quest.condition.value))
                        {
                            quests[i].questCompleted = true;
                            completed++;
                        }
                        else
                        {
                            quests[i].questCompleted = false;
                        }
                        break;
                    // case "mass":
                    //     if (EvaluateCondition(mass, quest.condition.@operator, quest.condition.value))
                    //     {
                    //         quests[i].questCompleted = true;
                    //         completed++;
                    //     }
                    //     else
                    //     {
                    //         quests[i].questCompleted = false;
                    //     }
                    //     break;
                    // case "weight":
                    //     if (EvaluateCondition(weight, quest.condition.@operator, quest.condition.value))
                    //     {
                    //         quests[i].questCompleted = true;
                    //         completed++;
                    //     }
                    //     else
                    //     {
                    //         quests[i].questCompleted = false;
                    //     }
                    //     break;
                    // case "friction":
                    //     if (EvaluateCondition(friction, quest.condition.@operator, quest.condition.value))
                    //     {
                    //         quests[i].questCompleted = true;
                    //         completed++;
                    //     }
                    //     else
                    //     {
                    //         quests[i].questCompleted = false;
                    //     }
                    //     break;
                    // case "force":
                    //     if (EvaluateCondition(force, quest.condition.@operator, quest.condition.value))
                    //     {
                    //         quests[i].questCompleted = true;
                    //         completed++;
                    //     }
                    //     else
                    //     {
                    //         quests[i].questCompleted = false;
                    //     }
                    //     break;
                    case "objects":
                        List<string> check_counter = new List<string>(quest.condition.value_array);
                        GameObject[] objects = GameObject.FindGameObjectsWithTag("InputObject");
                        foreach (GameObject obj in objects)
                        {
                            if(check_counter.Count == 0) break;
                            if(obj.GetComponent<InputObject>() != null)
                            {
                                CardObject card = obj.GetComponent<InputObject>().card;
                                if(card == null) continue;
                                if (check_counter.Contains(card.itemName))
                                {
                                    check_counter.Remove(card.itemName);
                                }
                            }
                        }
                        if(quest.condition.@operator == "includes")
                        {
                            if(check_counter.Count == 0)
                            {
                                quests[i].questCompleted = true;
                                completed++;
                            }
                            else
                            {
                                quests[i].questCompleted = false;
                            }
                        }else if(quest.condition.@operator == "excludes")
                        {
                            if(check_counter.Count == quest.condition.value_array.Length)
                            {
                                quests[i].questCompleted = true;
                                completed++;
                            }
                            else
                            {
                                quests[i].questCompleted = false;
                            }
                        }
                        break;
                }
                i++;
            }
            if(i == completed) isCompleated = true;
        }
    }

    void UpdateMeteric()
    {
        float total = 0f;
        GameObject[] objects = GameObject.FindGameObjectsWithTag("InputObject");
        foreach (GameObject obj in objects)
        {
            if(obj.GetComponent<InputObject>() != null)
            {
                CardObject card = obj.GetComponent<InputObject>().card;
                if(card == null) continue;
                float object_length = obj.transform.position.x;
                float force = card.mass * 10 * object_length;
                total -= force;
            }
        }
        direction = -total;
    }
}
