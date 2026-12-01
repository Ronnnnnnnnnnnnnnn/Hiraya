using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Quiz : MonoBehaviour
{
    [Header("Mga object")]
    [SerializeField] GameObject panel;
    [SerializeField] GameObject controls;
    [SerializeField] GameObject questionScreen;
    [SerializeField] GameObject correctScreen;
    [SerializeField] LanguageText question;
    [SerializeField] Button[] choices;
    [SerializeField] Image[] pictures;
    [SerializeField] Sprite normalBlock;
    [SerializeField] Sprite wrongBlock;
    [SerializeField] Image correctPicture;
    [SerializeField] LanguageText correctText;
    [SerializeField] Spelling spelling;
    [SerializeField] GameObject spellButton;
    [SerializeField] Matching matching;
    [SerializeField] GameObject matchButton;

    WordItem item;
    int correctChoice;

    public bool IsOpen => panel.activeSelf || spelling.IsOpen || matching.IsOpen;

    public void Show(WordItem newItem)
    {
        item = newItem;
        VoiceButton.SetClips(item.Voice, item.Voice);

        int count = GameData.IsOlder ? 3 : 2;   // 3+ = 2 pagpipilian, 6+ = 3
        correctChoice = Random.Range(0, count);

        List<WordItem> others = new List<WordItem>(WordItem.All);
        others.Remove(item);

        for (int i = 0; i < choices.Length; i++)
        {
            choices[i].gameObject.SetActive(i < count);
            if (i >= count) continue;

            WordItem shown = item;
            if (i != correctChoice)
            {
                int pick = Random.Range(0, others.Count);
                shown = others[pick];
                others.RemoveAt(pick);   // para walang umulit
            }

            pictures[i].sprite = shown.Picture;
            choices[i].image.sprite = normalBlock;
            choices[i].interactable = true;
        }

        if (GameData.IsOlder) question.ShowOther(0, item.Word.ToLower());   // 6+
        else question.Show(item.Word.ToLower());
        questionScreen.SetActive(true);
        correctScreen.SetActive(false);
        panel.SetActive(true);
    }

    public void Choose(int number)
    {
        if (number == correctChoice)
        {
            GameData.MarkFound(item.Word);   // bilang na ang salita
            correctPicture.sprite = item.Picture;
            matchButton.SetActive(Matching.Available);
            spellButton.SetActive(Spelling.CanSpell(item));
            correctText.Show(item.Word.ToLower());
            questionScreen.SetActive(false);
            correctScreen.SetActive(true);
        }
        else
        {
            choices[number].image.sprite = wrongBlock;
            choices[number].interactable = false;
            question.ShowOther(GameData.IsOlder ? 2 : 1, item.Word.ToLower());   // maling sagot
        }
    }
    public void TrySpelling()
    {
        panel.SetActive(false);
        spelling.Show(item);
    }
    public void TryMatching()
    {
        panel.SetActive(false);
        matching.Show(item);
    }

    public void Close()
    {
        panel.SetActive(false);
        controls.SetActive(true);
    }
}
