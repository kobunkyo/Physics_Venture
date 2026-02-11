using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SettingData
{
    public float master_volume = 100f;
    public float sound_effect_volume = 100f;
    public float ambient_volume = 100f;
    public float ui_volume = 100f;
}

[System.Serializable]
public class DaysModifier
{
    public DaysModifierData[] days_modifier;
}

[System.Serializable]
public class DaysModifierData
{
    public int days;
    public string starter_dialogue;
    public string spawn_scene;
    public Vector2 spawn_location;
    public OngoingQuest[] ongoing_quest;
}

[System.Serializable]
public class OngoingQuest
{
    public string[] @event;
    public string title;
}

[System.Serializable]
public class SaveData
{
    public int daysCounter;
    public List<string> achievedEvents = new List<string>();
    public int activityLeft;
    public string lastScene;
    public Vector3 playerPosition;
}

public enum ScreenType
{
    Gameplay,
    Quest,
    Home,
    Passthru
}

public static class GameManager
{
    public static ScreenType screenType = ScreenType.Gameplay;
    public static string CurrentScene { get; private set; }
    public static int DaysCounter { get; private set; } = 1;
    public static List<string> AchievedEvents { get; private set; } = new List<string>(){ "Day_Event_1" };
    public static int ActivityLeft { get; set; } = 2;
    private static string savePath = Path.Combine(Application.persistentDataPath, "saveData.json");
    private static Vector3? pendingPlayerPosition = null;
    private static bool hudLoaded = false;
    private static string previousScene = null;
    private const string HomeSceneName = "HomeScreen";
    private const string QuestSceneName = "QuestScreen";
    private const string Quest2SceneName = "Quest2Screen";
    private const string Quest3SceneName = "Quest3Screen";
    private const string DayTransitionSceneName = "DayTransitionScreen";
    public static QuestData questData;
    public static bool is_starting = true;
    public static DaysModifier daysModifer = LoadDaysModifier();
    public static SettingData setting_data = new SettingData
        {
            master_volume = 100f,
            sound_effect_volume = 100f,
            ambient_volume = 100f,
            ui_volume = 100f,
        };

    public static void LoadSetting()
    {
        string path = Path.Combine(Application.persistentDataPath, "settingData.json");
        if(File.Exists(path))
        {
            string json = File.ReadAllText(path);
            setting_data = JsonUtility.FromJson<SettingData>(json);
        }
        else
        {
            setting_data = new SettingData
            {
                master_volume = 100f,
                sound_effect_volume = 100f,
                ambient_volume = 100f,
                ui_volume = 100f,
            };
        }
    }
    public static void SaveSetting()
    {
        string json = JsonUtility.ToJson(setting_data, true);
        File.WriteAllText(Path.Combine(Application.persistentDataPath, "settingData.json"), json);
        Debug.Log("[GameManager] Setting Data saved to: " + savePath);
    }
    
    // --- OPEN SCENE ---
    public static void OpenScene(string sceneName, Vector3? playerPosition = null, bool starting = false)
    {
        CurrentScene = sceneName;

        // Simpan posisi player + set Z fix
        if (playerPosition.HasValue)
        {
            Vector3 pos = playerPosition.Value;
            pos.z = -0.1f;
            pendingPlayerPosition = pos;
        }
        Debug.Log("prev: " + previousScene);
        // Unload previous gameplay scene
        if (previousScene != null && previousScene != sceneName && !starting)
        {
            try
            {
                SceneManager.UnloadSceneAsync(previousScene);
            }
            catch (System.Exception)
            {
            }
        }
        // Load gameplay scene
        SceneManager.LoadScene(sceneName, starting ? LoadSceneMode.Single : LoadSceneMode.Additive);
        SceneManager.sceneLoaded += OnSceneLoaded;

        previousScene = sceneName;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        // HUD hanya diload sekali
        if (!hudLoaded)
        {
            SceneManager.LoadScene("HUDScreen", LoadSceneMode.Additive);
            hudLoaded = true;

            // Ini penting: jadikan HUD persistent
            Scene hud = SceneManager.GetSceneByName("HUDScreen");
            foreach (GameObject obj in hud.GetRootGameObjects())
                UnityEngine.Object.DontDestroyOnLoad(obj);
        }

        // Set Active Scene ke gameplay (bukan HUD)
        SceneManager.SetActiveScene(scene);

        // Spawn atau temukan player
        SetupPlayer();
    }

    private static void SetupPlayer()
    {
        GameObject player = GameObject.FindWithTag("Player");

        // Spawn prefab jika tidak ada
        if (player == null)
        {
            Vector3 spawnPos = pendingPlayerPosition ?? Vector3.zero;
            GameObject prefab = Resources.Load<GameObject>("Prefabs/Entity/Player");
            player = UnityEngine.Object.Instantiate(prefab, spawnPos, Quaternion.identity);
        }
        else
        {
            if(pendingPlayerPosition != null) player.transform.position = pendingPlayerPosition ?? Vector3.zero;
        }

        GameObject camera = GameObject.FindWithTag("MainCamera");

        // Spawn prefab jika tidak ada
        if (camera == null)
        {
            Vector3 cameraPos = new Vector3(0, 0, -10);
            if (pendingPlayerPosition.HasValue)
            {
                cameraPos.x = pendingPlayerPosition.Value.x;
                cameraPos.y = pendingPlayerPosition.Value.y;
            }
            GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/Main Camera");
            camera = UnityEngine.Object.Instantiate(prefab, cameraPos, Quaternion.identity);
        }

        // Atur posisi
        // if (pendingPlayerPosition.HasValue)
        //     player.transform.position = pendingPlayerPosition.Value;
    }

    // --- LOAD FILE DATA ---
    public static bool LoadFileData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            DaysCounter = data.daysCounter;
            AchievedEvents = data.achievedEvents;
            ActivityLeft = data.activityLeft;
            CurrentScene = data.lastScene;
            pendingPlayerPosition = data.playerPosition;

            if (!string.IsNullOrEmpty(CurrentScene))
            {
                OpenScene(CurrentScene, pendingPlayerPosition, true);
            } 

            Debug.Log("[GameManager] Data loaded successfully!");
            return true;
        }
        else
        {
            Debug.LogWarning("[GameManager] No save file found!");
            return false;
        }
    }

    // --- SAVE FILE DATA ---
    public static void SaveFileData()
    {
        SaveData data = new SaveData
        {
            daysCounter = DaysCounter,
            achievedEvents = AchievedEvents,
            activityLeft = ActivityLeft,
            lastScene = CurrentScene,
            playerPosition = Vector3.zero
        };

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            data.playerPosition = player.transform.position;
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("[GameManager] Data saved to: " + savePath);
    }

    // --- SET NEXT DAY ---
    public static void SetNextDay()
    {
        AddAchievedEvent("Day_Event_" + (DaysCounter+1).ToString());
        RemoveAchievedEvent("Day_Event_" + DaysCounter.ToString());
        DaysCounter++;
        ActivityLeft = 2;
        hudLoaded = false;
        SceneManager.LoadScene(DayTransitionSceneName, LoadSceneMode.Single);
        Debug.Log("[GameManager] Next day: " + DaysCounter);
    }

    // --- SET NEXT DAY ---
    public static void SetNewGame()
    {
        AchievedEvents.Clear();
        AddAchievedEvent("Day_Event_1");
        ActivityLeft = 2;
        DaysCounter = 1;
        hudLoaded = false;
        SceneManager.LoadScene(DayTransitionSceneName, LoadSceneMode.Single);

        Debug.Log("[GameManager] Setup New Game!");
    }

    // --- HELPER FUNCTION: ADD ACHIEVEMENT ---
    public static void AddAchievedEvent(string eventName)
    {
        if (!AchievedEvents.Contains(eventName))
        {
            AchievedEvents.Add(eventName);
        }
    }
    public static void RemoveAchievedEvent(string eventName)
    {
        AchievedEvents.Remove(eventName);
    }

    public static void SetHUDLoaded(bool loaded)
    {
        hudLoaded = loaded;
    }

    public static void ExitToMenu()
    {
        
        // int loadedCount = SceneManager.sceneCount;

        // for (int i = 0; i < loadedCount; i++)
        // {
        //     Scene scene = SceneManager.GetSceneAt(i);
        //     SceneManager.UnloadSceneAsync(scene);
        // }
        SceneManager.LoadSceneAsync(HomeSceneName, LoadSceneMode.Single);
        SetHUDLoaded(false);
        previousScene = null;
    }

    public static void LoadQuestData(string questTarget)
    {
        hudLoaded = false;
        TextAsset jsonFile = Resources.Load<TextAsset>(questTarget);
        questData = JsonUtility.FromJson<QuestData>(jsonFile.text);
        if(questData.quest_type == "cart")
        {
            SceneManager.LoadSceneAsync(QuestSceneName, LoadSceneMode.Single);
        }else if(questData.quest_type == "seesaw")
        {
            SceneManager.LoadSceneAsync(Quest2SceneName, LoadSceneMode.Single);
        }else if(questData.quest_type == "pulley")
        {
            SceneManager.LoadSceneAsync(Quest3SceneName, LoadSceneMode.Single);
        }
    }

    static DaysModifier LoadDaysModifier(){
        try
        {
            TextAsset jsonFile = Resources.Load<TextAsset>("quest_modifier");
            return JsonUtility.FromJson<DaysModifier>(jsonFile.text);
        }
        catch (Exception e)
        {
            Debug.LogError("Error load days modifier: " + e);
            return null;
        }
    }
}
