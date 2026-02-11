using UnityEngine;
using UnityEngine.UI;

public class SettingSlider : MonoBehaviour
{
    public string settingTarget;
    void Start()
    {
        Slider slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(s =>
        {
            switch (settingTarget)
            {
                case "master":
                    GameManager.setting_data.master_volume = s;
                break;
                case "sound_effect":
                    GameManager.setting_data.sound_effect_volume = s;
                break;
                case "ambient":
                    GameManager.setting_data.ambient_volume = s;
                break;
                case "ui":
                    GameManager.setting_data.ui_volume = s;
                break;
                default:
                break;
            }
        });

        switch (settingTarget)
        {
            case "master":
                slider.value = GameManager.setting_data.master_volume;
            break;
            case "sound_effect":
                slider.value = GameManager.setting_data.sound_effect_volume;
            break;
            case "ambient":
                slider.value = GameManager.setting_data.ambient_volume;
            break;
            case "ui":
                slider.value = GameManager.setting_data.ui_volume;
            break;
            default:
            break;
        }
    }
}
