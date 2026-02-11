using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "DialogueManager", menuName = "Game/Dialogue Manager")]
public class DialogueManager : ScriptableObject
{
    [Header("Runtime Data")]
    public DialogueData activeDialogueData;
    public int currentLineIndex = 0;
    public bool isActive = false;
    public int currentDialogueID = -1;

    private const string dialogueSceneName = "DialogueScreen";
    private const string HUDSceneName = "HUDScreen";
    private DialogueUI dialogueUI;

    public void StartDialogue(DialogueData data)
    {
        if (data == null || data.dialogue == null || data.dialogue.Count == 0)
        {
            Debug.LogWarning("DialogueData kosong atau DialogueManager sedang aktif.");
            return;
        }

        activeDialogueData = data;
        currentLineIndex = 0;
        isActive = true;

        // Buka overlay scene (UI)
        if (!SceneManager.GetSceneByName(dialogueSceneName).isLoaded)
        {
            try
            {
                SceneManager.UnloadSceneAsync(HUDSceneName);
            }
            catch (System.Exception ex){}
            SceneManager.LoadSceneAsync(dialogueSceneName, LoadSceneMode.Additive).completed += (op) =>
            {
                InitializeUI();
            };
        }
        else
        {
            InitializeUI();
        }
    }

    private void InitializeUI()
    {
        dialogueUI = Object.FindFirstObjectByType<DialogueUI>();
        if (dialogueUI != null)
        {
            dialogueUI.BindManager(this);
            UpdateCurrentLine();
        }
        else
        {
            Debug.LogWarning("DialogueUI tidak ditemukan di scene overlay!");
        }
    }

    public void NextLine()
    {
        if (!isActive) return;

        currentLineIndex++;
        if (currentLineIndex >= activeDialogueData.dialogue.Count)
        {
            EndDialogue();
            return;
        }

        UpdateCurrentLine();
    }

    public DialogueEntry GetCurrentEntry()
    {
        if (activeDialogueData == null || activeDialogueData.dialogue == null) return null;

        if (currentLineIndex < 0 || currentLineIndex >= activeDialogueData.dialogue.Count)
            return null;

        return activeDialogueData.dialogue[currentLineIndex];
    }

    private void UpdateCurrentLine()
    {
        DialogueEntry entry = GetCurrentEntry();
        if (entry == null) return;

        if (dialogueUI != null)
        {
            if(entry.add_achived_event != null)
            {
                foreach(string achivement in entry.add_achived_event)
                {
                    GameManager.AddAchievedEvent(achivement);
                }
            }
            if(entry.remove_achived_event != null)
            {
                foreach(string achivement in entry.remove_achived_event)
                {
                    GameManager.RemoveAchievedEvent(achivement);
                }
            }
            
            if(entry.end_of_day == true)
            {
                GameManager.SetNextDay();
            }
            
            if(entry.set_time != -1)
            {
                int time = entry.set_time;
                if (time > 2)
                {
                    GameManager.ActivityLeft = 2;
                }
                else if (time < 0)
                {
                    GameManager.ActivityLeft = 0;
                }
                else
                {
                    GameManager.ActivityLeft = time;
                }
            }

            dialogueUI.UpdateDialogue(entry);
        }
    }

    public void EndDialogue()
    {
        isActive = false;
        activeDialogueData = null;
        currentDialogueID = -1;

        if (SceneManager.GetSceneByName(dialogueSceneName).isLoaded)
        {
            SceneManager.UnloadSceneAsync(dialogueSceneName);
            SceneManager.LoadSceneAsync(HUDSceneName, LoadSceneMode.Additive);
        }
    }
}
