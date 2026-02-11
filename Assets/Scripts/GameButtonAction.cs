using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameButtonAction : MonoBehaviour
{
    public ScreenType screenType = ScreenType.Gameplay;
    private const string pauseSceneName = "PauseScreen";
    private const string HUDSceneName = "HUDScreen";
    private const string SettingSceneName = "SettingScreen";
    private const string HomeSceneName = "HomeScreen";
    public GameObject CauntionPanel;
    public GameObject CreditPanel;
    public GameObject HintPanel;
    public GameObject BasePanel;
    public GameObject QuestPanel;
    public GameObject FeedbackPanel;

    void Start()
    {
        if(screenType != ScreenType.Passthru)
        {
            GameManager.screenType = screenType;
            GameManager.LoadSetting();
        }
        if(screenType == ScreenType.Gameplay && QuestPanel != null)
        {
            DaysModifierData data = Array.Find(GameManager.daysModifer.days_modifier, f => f.days == GameManager.DaysCounter);
            bool has_quest = false;
            if(data != null && data.ongoing_quest != null) for(int i = 0; i < data.ongoing_quest.Length; i++)
            {
                has_quest = true;
                GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/QuestLine");
                GameObject quest_line = Instantiate(prefab, QuestPanel.transform.position, Quaternion.identity, QuestPanel.transform);
                QuestLine quest = quest_line.GetComponent<QuestLine>();
                quest.quest_index = i;
                quest.event_list = data.ongoing_quest[i].@event;
                quest.title = data.ongoing_quest[i].title;
            }
            if (!has_quest)
            {
                QuestPanel.SetActive(false);
            }
        }

        if (FeedbackPanel != null && !GameManager.is_starting && UnityEngine.Random.Range(0, 10) == 0)
        {
            FeedbackPanel.SetActive(true);
        }
        GameManager.is_starting = false;
    }
    public void playButtonSound()
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/ClickSound");
        Instantiate(prefab, transform.position, Quaternion.identity);
    }

    public void NewGame()
    {
        GameManager.SetNewGame();
    }

    public void LoadGame()
    {
        if (!GameManager.LoadFileData())
        {
            CauntionPanel.SetActive(true);
            BasePanel.SetActive(false);
        }
    }
    
    public void SaveGame()
    {
        GameManager.SaveFileData();
    }

    public void OpenScene(string sceneName)
    {
        GameManager.OpenScene(sceneName, new Vector3(0.0f, 0.0f, -0.1f), true);
    }

    public void NextDay()
    {
        GameManager.SetNextDay();
    }

    public void Pause()
    {
        if(GameManager.screenType == ScreenType.Gameplay)
        {
            SceneManager.UnloadSceneAsync(HUDSceneName);
            SceneManager.LoadSceneAsync(pauseSceneName, LoadSceneMode.Additive);
        }else if(GameManager.screenType == ScreenType.Quest)
        {
            SceneManager.sceneLoaded += RemoveEventSystem;
            SceneManager.LoadScene(pauseSceneName, LoadSceneMode.Additive);
        }
    }

    public void Continue()
    {
        if(GameManager.screenType == ScreenType.Gameplay)
        {
            SceneManager.UnloadSceneAsync(pauseSceneName);
            SceneManager.LoadSceneAsync(HUDSceneName, LoadSceneMode.Additive);
        }else if(GameManager.screenType == ScreenType.Quest)
        {
            SceneManager.UnloadSceneAsync(pauseSceneName);
        }
    }

    public void ExitToMenu()
    {
        GameManager.ExitToMenu();
    }

    private void RemoveEventSystem(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= RemoveEventSystem;
        foreach (var root in scene.GetRootGameObjects())
        {
            var es = root.GetComponentInChildren<UnityEngine.EventSystems.EventSystem>();
            if (es != null)
            {
                Destroy(es.gameObject);
                break;
            }
        }
    }
 
    public void CloseCaution()
    {
        CauntionPanel.SetActive(false);
        BasePanel.SetActive(true);
    }
    public void OpenHint()
    {
        HintPanel.SetActive(true);
    }
    public void CloseHint()
    {
        HintPanel.SetActive(false);
    }
    public void OpenSetting()
    {
        SceneManager.LoadScene(SettingSceneName, LoadSceneMode.Additive);
        // if(GameManager.screenType == ScreenType.Home)
        // {
        //     BasePanel.SetActive(false); 
        // }else if(GameManager.screenType == ScreenType.Gameplay)
        // {
        //     SceneManager.UnloadSceneAsync(pauseSceneName);
        // }
        if(BasePanel != null)
        {
            BasePanel.SetActive(false);
        }
    }
    async public void CloseSetting()
    {
        //save setting bla bla bla
        if(GameManager.screenType == ScreenType.Home)
        {
            SceneManager.LoadScene(HomeSceneName, LoadSceneMode.Single);
        }
        else
        {
            await SceneManager.UnloadSceneAsync(pauseSceneName);
            SceneManager.LoadScene(pauseSceneName, LoadSceneMode.Additive);
            await SceneManager.UnloadSceneAsync(SettingSceneName);
        }
        GameManager.SaveSetting();
    }

    public void OpenCredit()
    {
        CreditPanel.SetActive(true);
        BasePanel.SetActive(false);
    }
    public void CloseCredit()
    {
        CreditPanel.SetActive(false);
        BasePanel.SetActive(true);
    }

    public void ExitGame() {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    public void OpenFeedback()
    {
        Application.OpenURL("https://forms.gle/XKh9yDEmneEiyG9j8");
    }
    public void CloseFeedback()
    {
        FeedbackPanel.SetActive(false);
    }
    public void OpenPanel(GameObject open)
    {
        open.SetActive(true);
    }
    public void ClosePanel(GameObject close)
    {
        close.SetActive(false);
    }
}
