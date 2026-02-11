using UnityEngine;

public class EventActivityModifier : MonoBehaviour
{
    public enum TargetModifier
    {
        Dialogue,
        Active,
        Teleportation,
        Position
    }
    [System.Serializable]
    public class ModifierEntry
    {
        public string[] event_names;
        public string value;
        public TargetModifier target;
    }

    public ModifierEntry[] modifiers;

    private bool teleportationBuffer = true;
    private string dialogueBuffer;
    private Vector3 positionBuffer;
    void Start()
    {
        NPC npc = GetComponent<NPC>();
        DialogueTrigger dialogue_trigger = GetComponent<DialogueTrigger>();
        Teleporter teleporter = GetComponent<Teleporter>();
        if(npc != null)
        {
            dialogueBuffer = npc.dialogueTarget;
        }
        if(dialogue_trigger != null)
        {
            dialogueBuffer = dialogue_trigger.dialogueTarget;
        }
        if(teleporter != null)
        {
            teleportationBuffer = teleporter.enableTeleporter;
            dialogueBuffer = teleporter.dialogueTarget;
        }
        positionBuffer = this.transform.position;
    }
    void Update()
    {
        RestoreBufferState();

        foreach (var m in modifiers)
        {
            if (AllEventsAchieved(m.event_names))
            {
                HandleModifier(m);
            }
        }
    }


    bool AllEventsAchieved(string[] eventNames)
    {
        // Kalau tidak ada syarat event → langsung true
        if (eventNames == null || eventNames.Length == 0)
            return true;

        foreach (string e in eventNames)
        {
            if (!GameManager.AchievedEvents.Contains(e))
                return false;
        }
        return true;
    }

    void HandleModifier(ModifierEntry data)
    {
        if(data.target == TargetModifier.Dialogue)
        {
            NPC npc = GetComponent<NPC>();
            if(npc != null)
            {
                npc.dialogueTarget = data.value;
            }
            DialogueTrigger dialogue_trigger = GetComponent<DialogueTrigger>();
            if(dialogue_trigger != null)
            {
                dialogue_trigger.dialogueTarget = data.value;
            }
            Teleporter teleporter = GetComponent<Teleporter>();
            if (teleporter != null)
                teleporter.dialogueTarget = data.value;
        }
        
        if(data.target == TargetModifier.Active)
        {
            gameObject.SetActive(data.value == "True");
        }

        if(data.target == TargetModifier.Teleportation)
        {
            Teleporter teleporter = GetComponent<Teleporter>();
            if (teleporter != null)
                teleporter.enableTeleporter = data.value == "True";
        }

        if(data.target == TargetModifier.Position)
        {
            string[] coords = data.value.Split(' ');
            if(coords.Length == 2)
            {
                float x, y;
                if(float.TryParse(coords[0], out x) && float.TryParse(coords[1], out y))
                {
                    this.transform.position = new Vector3(x, y, positionBuffer.z);
                }
            }
        }
    }
    void RestoreBufferState()
    {
        // Restore active state
        // if (gameObject.activeSelf != teleportationBuffer)
        //     gameObject.SetActive(teleportationBuffer);

        //REstore active teleporter
        Teleporter teleporter = GetComponent<Teleporter>();
        if (teleporter != null && teleporter.enableTeleporter != teleportationBuffer)
            teleporter.enableTeleporter = teleportationBuffer;
            
        // Restore dialogue kalau ada Teleporter
        if (teleporter != null && teleporter.dialogueTarget != dialogueBuffer)
            teleporter.dialogueTarget = dialogueBuffer;

        // Restore dialogue kalau ada NPC
        NPC npc = GetComponent<NPC>();
        if (npc != null && npc.dialogueTarget != dialogueBuffer)
            npc.dialogueTarget = dialogueBuffer;
            
        // Restore dialogue kalau ada DialogueTrigger
        DialogueTrigger dialogue_trigger = GetComponent<DialogueTrigger>();
        if (dialogue_trigger != null && dialogue_trigger.dialogueTarget != dialogueBuffer)
            dialogue_trigger.dialogueTarget = dialogueBuffer;

        // Restore position
        if (this.transform.position != positionBuffer)
            this.transform.position = positionBuffer;
    }

}
