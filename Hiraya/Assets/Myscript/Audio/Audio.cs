using UnityEngine;
using UnityEngine.UI;

public class Audio : MonoBehaviour
{
    [SerializeField] AudioSource music;
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioClip click;

    void Start()
    {
        ApplyVolume();
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button button in buttons)
            button.onClick.AddListener(PlayClick);
    }

    public void ApplyVolume()
    {
        music.volume = GameData.MusicLevel / 4f;
        sfx.volume = GameData.SfxLevel / 4f;
    }

    public void PlayClick() => sfx.PlayOneShot(click);
}