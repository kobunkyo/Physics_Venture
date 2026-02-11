using UnityEngine;
using UnityEngine.UI;

public class SoundHandler : MonoBehaviour
{
    AudioSource audio_source;    
    Button button;
    public string settingTarget;
    public float volume = 100f;
    public bool playOnce = false;
    void Start()
    {
        audio_source = GetComponent<AudioSource>();
        button = GetComponent<Button>();
        if(button != null)
        {
            button.onClick.AddListener(() =>
            {
                GameObject prefab = Resources.Load<GameObject>("Prefabs/Utility/ClickSound");
                Instantiate(prefab, transform.position, Quaternion.identity);
            });
        }

        if (playOnce)
        {
            Destroy(gameObject, audio_source.clip.length);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(audio_source != null) switch (settingTarget)
        {
            case "sound_effect":
                audio_source.volume = GameManager.setting_data.sound_effect_volume * GameManager.setting_data.master_volume * volume / 100;
            break;
            case "ambient":
                audio_source.volume = GameManager.setting_data.ambient_volume * GameManager.setting_data.master_volume * volume / 100;
            break;
            case "ui":
                audio_source.volume = GameManager.setting_data.ui_volume * GameManager.setting_data.master_volume * volume / 100;
            break;
            default:
            break;
        }
    }
}
