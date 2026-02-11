using System.Collections;
using TMPro;
using UnityEngine;

public class DayTransition : MonoBehaviour
{
    public DialogueManager manager;
    public TMP_Text text;
    public TMP_Text textBackground;
    string textReplacement = "";
    bool isTriggered = false;
    float deltaTime = 0f;
    void Start()
    {
        text.text = textReplacement;
        textBackground.text = textReplacement;
    }

    void Update()
    {
        text.text = textReplacement;
        textBackground.text = textReplacement;
        if (!isTriggered)
        {
            if(deltaTime > 2f)
            {
                isTriggered = true;
                if(GameManager.DaysCounter == 1)
                {
                    StartCoroutine(PlayTextRoutineStarter("Day " + GameManager.DaysCounter, 2f));
                }
                else{
                    StartCoroutine(PlayTextRoutine("Day " + (GameManager.DaysCounter - 1), "Day " + GameManager.DaysCounter, 2f));
                }
            }
        }
        deltaTime += Time.deltaTime;
    }

    IEnumerator PlayTextRoutine(string before, string after, float duration)
    {
        textReplacement = "";
        float per_sequence_duration = duration * 0.3f;
        float before_sequence_duration = per_sequence_duration / before.Length;
        float after_sequence_duration = per_sequence_duration / after.Length;

        for (int i = 0; i <= before.Length; i++)
        {
            textReplacement = before.Substring(0, i);
            yield return new WaitForSeconds(duration * 0.1f);
        }

        yield return new WaitForSeconds(per_sequence_duration);

        for (int i = before.Length; i >= 0; i--)
        {
            textReplacement = before.Substring(0, i);
            yield return new WaitForSeconds(before_sequence_duration);
        }
 
        for (int i = 0; i <= after.Length; i++)
        {
            textReplacement = after.Substring(0, i);
            yield return new WaitForSeconds(after_sequence_duration);
        }
    }

    IEnumerator PlayTextRoutineStarter(string before, float duration)
    {
        textReplacement = "";
        float before_sequence_duration = duration * 0.7f / before.Length;

        yield return new WaitForSeconds(duration * 0.3f);
        for (int i = 0; i <= before.Length; i++)
        {
            textReplacement = before.Substring(0, i);
            yield return new WaitForSeconds(before_sequence_duration);
        }
    }

    public void OpenNextDay()
    {
        if(deltaTime <= 9.5f) return;
        
        foreach(DaysModifierData data in GameManager.daysModifer.days_modifier){
            if(data.days == GameManager.DaysCounter){
                if(data.spawn_scene != null){
                    GameManager.OpenScene(data.spawn_scene, data.spawn_location, true);
                    
                    if(data.starter_dialogue != null && data.starter_dialogue != ""){
                        if (manager == null) return;
                        GameManager.SetHUDLoaded(true);
                        TextAsset jsonFile = Resources.Load<TextAsset>(data.starter_dialogue);
                        DialogueData dialogueData = JsonUtility.FromJson<DialogueData>(jsonFile.text);

                        manager.StartDialogue(dialogueData);
                    }
                }

                break;
            }
        } 
    }
}
