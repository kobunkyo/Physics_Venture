using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestSystem3 : QuestSystem
{
    private int direction = 0;
    public Transform hook_1;
    public Transform hook_2;

    void Update()
    {
        Vector3 pos = hook_1.localPosition;
        Vector3 pos2 = hook_2.localPosition;
        if (questManager.isStarted)
        {
            float duration = (float)Math.Pow((double)Math.Min(1, playDurationBuffer / playDuration), 1.4);
            switch (direction)
            {
                case 1:
                    pos.y = -0.4f + 0.6f * duration;
                    hook_1.localPosition = pos;
                    pos2.x = -2.5f - 0.6f * duration / 3;
                    pos2.y = 1.5f - 0.6f * duration;
                    hook_2.localPosition = pos2;
                    break;
                case -1:
                    pos.y = -0.4f - 0.2f * duration;
                    hook_1.localPosition = pos;
                    pos2.x = -2.5f + 0.2f * duration / 3;
                    pos2.y = 1.5f + 0.2f * duration;
                    hook_2.localPosition = pos2;
                    break;
                case 0:
                    pos.y = -0.4f;
                    hook_1.localPosition = pos;
                    pos2.x = -2.5f;
                    pos2.y = 1.5f;
                    hook_2.localPosition = pos2;
                    break;
            };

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
            ObjectContainer.SetActive(true);
            playDurationBuffer = 0f;
            pos.y = -0.4f;
            hook_1.localPosition = pos;
            pos2.x = -2.5f;
            pos2.y = 1.5f;
            hook_2.localPosition = pos2;
        }
        UpdateMeteric();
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

    public override void UpdateMeteric()
    {
        base.UpdateMeteric();
        if(force > Math.Abs(weight) / 2)
        {
            direction = 1;
        }
        else if(force < Math.Abs(weight) / 2)
        {
            direction = -1;
        }
        else
        {
            direction = 0;
        }
    }
}
