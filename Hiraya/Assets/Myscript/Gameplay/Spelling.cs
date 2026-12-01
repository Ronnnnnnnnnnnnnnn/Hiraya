using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Spelling : MonoBehaviour
{
    [Header("Mga object")]
    [SerializeField] Matching matching;
    [SerializeField] GameObject matchButton;
    [SerializeField] GameObject panel;
    [SerializeField] GameObject controls;
    [SerializeField] GameObject spellScreen;
    [SerializeField] GameObject doneScreen;
    [SerializeField] Image picture;
    [SerializeField] LanguageText instruction;
    [SerializeField] LanguageText sub;
    [SerializeField] Button[] boxes;
    [SerializeField] Button[] letters;
    [SerializeField] Sprite givenBlock;
    [SerializeField] Sprite blankBlock;
    [SerializeField] Sprite wrongBlock;
    [SerializeField] Image donePicture;
    [SerializeField] LanguageText doneText;

    const string Vowels = "AEIOU";
    const string Empty = "_";

    WordItem item;
    string word;
    readonly List<int> blanks = new List<int>();

    public bool IsOpen => panel.activeSelf;

    public static bool CanSpell(WordItem item) => item.Word.Length <= 10;

    public void Show(WordItem newItem)
    {
        item = newItem;
        word = item.Word.ToUpper();
        VoiceButton.SetClips(item.Voice, item.Voice);
        picture.sprite = item.Picture;
        donePicture.sprite = item.Picture;

        bool older = GameData.IsOlder;
        PickBlanks(older ? 2 : 1);
        ShowWord();
        ShowLetters(older ? 4 : 3);

        instruction.Show();
        if (older) sub.ShowOther(0);
        else sub.Show();

        spellScreen.SetActive(true);
        doneScreen.SetActive(false);
        panel.SetActive(true);
    }

    void PickBlanks(int count)
    {
        List<int> vowelPlaces = new List<int>();
        for (int i = 1; i < word.Length; i++)
            if (Vowels.IndexOf(word[i]) >= 0) vowelPlaces.Add(i);

        blanks.Clear();
        while (blanks.Count < count && vowelPlaces.Count > 0)
        {
            int pick = Random.Range(0, vowelPlaces.Count);
            blanks.Add(vowelPlaces[pick]);
            vowelPlaces.RemoveAt(pick);
        }
        blanks.Sort();
    }

    void ShowWord()
    {
        float size = Mathf.Min(150f, 1160f / word.Length - 10f);

        for (int i = 0; i < boxes.Length; i++)
        {
            boxes[i].gameObject.SetActive(i < word.Length);
            if (i >= word.Length) continue;

            ((RectTransform)boxes[i].transform).sizeDelta = new Vector2(size, size * 0.9f);
            bool blank = blanks.Contains(i);
            SetBox(i, blank ? Empty : word[i].ToString(), blank ? blankBlock : givenBlock);
            boxes[i].interactable = blank;
        }
    }

    void ShowLetters(int count)
    {
        List<string> choices = new List<string>();
        foreach (int place in blanks)
            if (!choices.Contains(word[place].ToString())) choices.Add(word[place].ToString());

        while (choices.Count < count)
        {
            string other = Vowels[Random.Range(0, Vowels.Length)].ToString();
            if (!choices.Contains(other)) choices.Add(other);
        }

        for (int i = 0; i < letters.Length; i++)
        {
            letters[i].gameObject.SetActive(i < count);
            if (i >= count) continue;

            int pick = Random.Range(0, choices.Count);
            letters[i].GetComponentInChildren<TMP_Text>().text = choices[pick];
            choices.RemoveAt(pick);
        }
    }

    public void TapLetter(int number)
    {
        int target = blanks.FindIndex(place => LetterAt(place) == Empty);
        if (target < 0) target = blanks.FindIndex(place => boxes[place].image.sprite == wrongBlock);
        if (target < 0) return;

        SetBox(blanks[target], letters[number].GetComponentInChildren<TMP_Text>().text, blankBlock);
    }

    public void TapBox(int number)
    {
        if (blanks.Contains(number)) SetBox(number, Empty, blankBlock);
    }

    public void Check()
    {
        if (blanks.Exists(place => LetterAt(place) == Empty))
        {
            instruction.Show();
            return;
        }

        bool right = true;
        foreach (int place in blanks)
        {
            if (LetterAt(place) == word[place].ToString()) continue;
            right = false;
            boxes[place].image.sprite = wrongBlock;
        }

        if (!right)
        {
            instruction.ShowOther(0);
            return;
        }

        doneText.Show(item.Word.ToLower());
        spellScreen.SetActive(false);
        matchButton.SetActive(Matching.Available);
        doneScreen.SetActive(true);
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

    string LetterAt(int place) => boxes[place].GetComponentInChildren<TMP_Text>().text;

    void SetBox(int place, string letter, Sprite block)
    {
        TMP_Text text = boxes[place].GetComponentInChildren<TMP_Text>();
        text.text = letter;
        text.color = block == givenBlock ? new Color32(48, 36, 99, 255) : new Color32(255, 255, 255, 255);
        boxes[place].image.sprite = block;
    }
}
