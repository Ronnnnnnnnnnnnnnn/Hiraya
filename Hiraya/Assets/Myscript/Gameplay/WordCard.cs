// Dinagdag ang quiz at TryIt sa tulong ng AI (Claude), 2026-12-01. Tingnan ang AI-ASSIST.md
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WordCard : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] GameObject controls;
    [SerializeField] Image picture;
    [SerializeField] TMP_Text word;
    [SerializeField] Player player;
    [SerializeField] Quiz quiz;

    WordItem current;

    public bool IsOpen => panel.activeSelf || quiz.IsOpen;

    public void Show(WordItem item)
    {
        current = item;
        picture.sprite = item.Picture;
        word.text = item.Word;
        VoiceButton.SetClips(item.Voice, item.Voice);

        player.Move(Vector3.zero);
        controls.SetActive(false);
        panel.SetActive(true);
    }

    public void TryIt()
    {
        panel.SetActive(false);
        quiz.Show(current);
    }

    public void Close()
    {
        panel.SetActive(false);
        controls.SetActive(true);
    }
}
