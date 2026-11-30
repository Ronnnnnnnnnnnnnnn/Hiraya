using UnityEngine;
using UnityEngine.UI;

public class VolumeControl : MonoBehaviour
{
    [SerializeField] bool isMusic;
    [SerializeField] Audio sound;
    [SerializeField] Image bar;
    [SerializeField] Sprite[] bars;   // 0 = empty, 4 = full
    [SerializeField] Image icon;
    [SerializeField] Sprite iconOn;
    [SerializeField] Sprite iconOff;

    int Level => isMusic ? GameData.MusicLevel : GameData.SfxLevel;

    void OnEnable() => Show();

    public void Change(int step)
    {
        if (isMusic) GameData.MusicLevel += step;
        else GameData.SfxLevel += step;
        sound.ApplyVolume();
        Show();
    }

    void Show()
    {
        bar.sprite = bars[Level];
        icon.sprite = Level > 0 ? iconOn : iconOff;
    }
}