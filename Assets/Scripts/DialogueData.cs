using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueOption
{
    public string text;
    public string next;
    public string quest;
}

[Serializable]
public class DialogueEntry
{
    public string speaker;
    public string text;
    public List<DialogueOption> options;
    public List<string> add_achived_event;
    public List<string> remove_achived_event;
    public string image;
    public bool end_of_day;
    public int set_time = -1;
}

[Serializable]
public class DialogueData
{
    public List<DialogueEntry> dialogue;
}
