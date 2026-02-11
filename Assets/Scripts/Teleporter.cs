using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [Header("Teleporter Settings")]
    public string targetScene;
    public string dialogueTarget = "";
    public Vector2 targetPosition; 
    public bool enableTeleporter = true;
    public DialogueManager manager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!enableTeleporter) return;
        if (collision.CompareTag("Player") && !collision.isTrigger)
        {
            
            if(dialogueTarget != null && dialogueTarget != "")
            {
                if (manager == null) return;
                GameManager.OpenScene(targetScene, targetPosition, true);
                GameManager.SetHUDLoaded(true);
                TextAsset jsonFile = Resources.Load<TextAsset>(dialogueTarget);
                Debug.Log(jsonFile);
                DialogueData data = JsonUtility.FromJson<DialogueData>(jsonFile.text);

                manager.StartDialogue(data);
            }
            else
            {
                GameManager.OpenScene(targetScene, targetPosition);
            }
        }
    }
}
