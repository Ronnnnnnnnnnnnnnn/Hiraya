using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class VoiceButton : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] Sprite normalIcon;
    [SerializeField] Sprite talkingIcon;

    static AudioClip english;
    static AudioClip filipino;

    public static void SetClips(AudioClip englishClip, AudioClip filipinoClip)
    {
        english = englishClip;
        filipino = filipinoClip;
    }

    public void PlayVoice()
    {
        AudioClip clip = GameData.IsFilipino ? filipino : english;
        float seconds = 0.5f;   // habang wala pang recording

        if (clip != null)
        {
            AudioSource voice = GetComponent<AudioSource>();
            voice.Stop();
            voice.clip = clip;
            voice.Play();
            seconds = clip.length;
        }

        icon.sprite = talkingIcon;
        CancelInvoke();
        Invoke(nameof(ShowNormal), seconds);
    }

    void ShowNormal() => icon.sprite = normalIcon;
}