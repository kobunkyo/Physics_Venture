[System.Serializable]
public class QuestData
{
    public string quest_type;
    public Quest[] quest_list;
    public string[] objects;
    public string[] predefine_objects;
    public float friction_modifier = 0.3f;
    public QuestResult result;
    public string hint;
}

[System.Serializable]
public class Quest
{
    public string title;
    public Condition condition;
}

[System.Serializable]
public class Condition
{
    public string type;
    public string @operator;
    public float value;
    public string[] value_array;
}

[System.Serializable]
public class QuestResult
{
    public string play_dialogue;
    public string[] add_achived_event;
    public string[] remove_achived_event;
}
