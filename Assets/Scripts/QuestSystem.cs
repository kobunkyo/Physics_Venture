using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System;
using System.Linq;
using Unity.Mathematics;

public class QuestSystem : MonoBehaviour
{
    public Transform firstWheel;
    public Transform secondWheel;
    public QuestManager questManager;
    public GameObject ObjectContainer;
    public Checkbox deleteButton;
    public Checkbox playButton;
    public TMP_Text massText;
    public TMP_Text forceText;
    public TMP_Text weightText;
    public TMP_Text frictionText;
    public QuestScoring scoringPanel;
    public TMP_Text hintText;

    public List<QuestBar> quests;
    // private float massBuffer;
    // private float accelerationBuffer;
    // private float forceBuffer;
    protected float mass = 0f;
    // private float acceleration = 0f;
    protected float friction = 0f;
    protected float weight = 0f;
    protected float force = 0f;

    public float playDuration = 10f;
    protected float playDurationBuffer = 0f;
    protected int repertition = 0;
    protected bool isCompleated = false;

    void OnEnable()
    {
        questManager.onRemoveHandler += TransferItem;
    }
    void Start()
    {
        repertition = 0;
        SetupQuest();
    }

    void Update()
    {
        if (questManager.isStarted)
        {

            if(force > friction)
            {
                firstWheel.Rotate(0f, 0f, Time.deltaTime * 50f * -Math.Sign(force));
                secondWheel.Rotate(0f, 0f, Time.deltaTime * 25f * -Math.Sign(force));
            }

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
        }
        UpdateMeteric();
    }
    
    public void ToggleDeleteMode()
    {
        questManager.isDeleteMode = !questManager.isDeleteMode;
        deleteButton.SetState(questManager.isDeleteMode);
    }

    void SetupQuest()
    {
        ResetQuest(true);
        if(GameManager.questData == null) return;
        
        GameObject[] objects = GameObject.FindGameObjectsWithTag("InputArea");
        Transform[] predefinedAreas = new Transform[GameManager.questData.predefine_objects.Length];
        foreach (GameObject obj in objects)
        {
            InputArea area = obj.GetComponent<InputArea>();
            if(area != null && area.predefinedIndex >= 0 && area.predefinedIndex < predefinedAreas.Length)
            {
                predefinedAreas[area.predefinedIndex] = area.transform;
            }
        }

        for (int i = 0; i < GameManager.questData.predefine_objects.Length; i++)
        {
            string objData = GameManager.questData.predefine_objects[i];
            if(objData == null) continue;
            CardObject card = Resources.Load<CardObject>("Objects/" + objData);
            if(card == null) continue;
            if(predefinedAreas[i] != null)
            {
                questManager.SpawnItem(card, true, predefinedAreas[i].position);
            }
            else
            {
                questManager.SpawnItem(card, true);
            }
        }
        
        foreach(string objData in GameManager.questData.objects)
        { 
            CardObject cardObject = Resources.Load<CardObject>("Objects/" + objData);
            if(cardObject == null) continue;
            
            GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/Card");
            GameObject card = Instantiate(prefab, ObjectContainer.transform.position, Quaternion.identity, ObjectContainer.transform);
            card.GetComponent<CardTemplate>().Initialize(cardObject);
        }

        if(GameManager.questData.quest_list != null)
        {
            for(int  i = 0; i < GameManager.questData.quest_list.Length; i++){
                quests[i].questTitleText = GameManager.questData.quest_list[i].title;
                quests[i].questCompleted = null;
            }
        }

        if(GameManager.questData.hint != null)
        {
            hintText.text = GameManager.questData.hint;
        }
    }

    void TransferItem(GameObject item)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/Card");
        GameObject card = Instantiate(prefab, ObjectContainer.transform.position, Quaternion.identity, ObjectContainer.transform);
        if(item.GetComponent<InputObject>() != null){
            card.GetComponent<CardTemplate>().Initialize(item.GetComponent<InputObject>().card);
            
            GameObject prefabSound = Resources.Load<GameObject>("Prefabs/Utility/ClickSound");
            Instantiate(prefabSound, transform.position, Quaternion.identity);
        }else if(item.GetComponent<HoverObject>() != null){
            card.GetComponent<CardTemplate>().Initialize(item.GetComponent<HoverObject>().card);
        }
        Destroy(item);
    }

    public virtual void ResetQuest(bool clearAll = false)
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag("InputObject");
        foreach (GameObject obj in objects)
        {
            if(obj.GetComponent<InputObject>() != null)
            {
                if(clearAll || !obj.GetComponent<InputObject>().isPredefined)
                {
                    TransferItem(obj);
                    Destroy(obj);
                }
            }
        }
        if(questManager.isStarted) repertition++;
        
        questManager.isDeleteMode = false;
        deleteButton.SetState(false);
        playButton.SetState(false);
        questManager.isStarted = false;
        quests[0].questCompleted = null;
        quests[1].questCompleted = null;
        quests[2].questCompleted = null;
        playDurationBuffer = 0f;

        mass = 0f;
        force = 0f;
        friction = 0f;
        weight = 0f;
    }

    public void StartQuest()
    {
        if (questManager.isStarted)
        {
            questManager.isStarted = false;
            questManager.isDeleteMode = false;
            deleteButton.SetState(false);
            playButton.SetState(false);

            quests[0].questCompleted = null;
            quests[1].questCompleted = null;
            quests[2].questCompleted = null;
            playDurationBuffer = 0f;
            repertition++;
        }else{
            Debug.Log("Quest Started");
            isCompleated = false;
            questManager.isStarted = true;
            questManager.isDeleteMode = false;
            deleteButton.SetState(false);
            playButton.SetState(true);
        }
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
                    case "mass":
                        if (EvaluateCondition(mass, quest.condition.@operator, quest.condition.value))
                        {
                            quests[i].questCompleted = true;
                            completed++;
                        }
                        else
                        {
                            quests[i].questCompleted = false;
                        }
                        break;
                    case "weight":
                        if (EvaluateCondition(weight, quest.condition.@operator, quest.condition.value))
                        {
                            quests[i].questCompleted = true;
                            completed++;
                        }
                        else
                        {
                            quests[i].questCompleted = false;
                        }
                        break;
                    case "friction":
                        if (EvaluateCondition(friction, quest.condition.@operator, quest.condition.value))
                        {
                            quests[i].questCompleted = true;
                            completed++;
                        }
                        else
                        {
                            quests[i].questCompleted = false;
                        }
                        break;
                    case "force":
                        if (EvaluateCondition(force, quest.condition.@operator, quest.condition.value))
                        {
                            quests[i].questCompleted = true;
                            completed++;
                        }
                        else
                        {
                            quests[i].questCompleted = false;
                        }
                        break;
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
    protected bool EvaluateCondition(float actualValue, string operator_, float targetValue)
    {
        int rounded_actual = (int)Mathf.Round(actualValue)*100;
        int rounded_target = (int)Mathf.Round(targetValue)*100;
        Debug.Log(rounded_actual + operator_ + rounded_target);
        switch (operator_)
        {
            case "==":
                return rounded_actual == rounded_target;
            case "!=":
                return rounded_actual != rounded_target;
            case ">":
                return rounded_actual > rounded_target;
            case "<":
                return rounded_actual < rounded_target;
            case ">=":
                return rounded_actual >= rounded_target;
            case "<=":
                return rounded_actual <= rounded_target;
            default:
                return false;
        }
    }

    public virtual void UpdateMeteric()
    {
        float mass_buffer = 0f;
        float friction_buffer = 0f;
        float weight_buffer = 0f;
        float force_buffer = 0f;
        GameObject[] objects = GameObject.FindGameObjectsWithTag("InputObject");
        foreach (GameObject obj in objects)
        {
            if(obj.GetComponent<InputObject>() != null)
            {
                CardObject card = obj.GetComponent<InputObject>().card;
                if(card == null) continue;
                mass_buffer += card.mass;
                force_buffer += card.force;
                if(card.force == 0)
                {
                    friction_buffer += card.mass;
                }
            }
        }
        weight_buffer = mass_buffer * 10;
        friction_buffer *= 10 * (GameManager.questData?.friction_modifier ?? 0f);
        mass = mass * 0.99f + mass_buffer * 0.01f;
        friction = friction * 0.99f + Math.Abs(friction_buffer) * 0.01f;
        weight = weight * 0.99f + weight_buffer * 0.01f;
        force_buffer = Math.Abs(force_buffer) - Math.Abs(friction_buffer);
        force = force * 0.99f + force_buffer * 0.01f;

        if(massText != null) massText.text = mass.ToString("F2") + "Kg";
        if(forceText != null) forceText.text = force.ToString("F2") + "N";
        if(frictionText != null) frictionText.text = friction.ToString("F2") + "N";
        if(weightText != null) weightText.text = weight.ToString("F2") + "N";
    }
}
