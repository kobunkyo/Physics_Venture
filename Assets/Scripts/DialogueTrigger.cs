using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public DialogueManager manager;
    public string dialogueTarget;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (manager == null || dialogueTarget == "" || collision.isTrigger == true) return;
        Debug.Log(dialogueTarget);
        TextAsset jsonFile = Resources.Load<TextAsset>(dialogueTarget);
        Debug.Log(jsonFile);
        DialogueData data = JsonUtility.FromJson<DialogueData>(jsonFile.text);

        manager.StartDialogue(data);
        manager.currentDialogueID = gameObject.GetInstanceID();
    }
}
