// AI-assisted (Claude), 2026-12-01. Tingnan ang AI-ASSIST.md
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Matching : MonoBehaviour
{
    [Header("Ilang pares (2 o 3)")]
    [SerializeField] int pairs = 3;

    [Header("Mga object")]
    [SerializeField] GameObject panel;
    [SerializeField] GameObject controls;
    [SerializeField] LanguageText instruction;
    [SerializeField] Button[] words;           // kaliwa
    [SerializeField] Button[] pictures;        // kanan
    [SerializeField] Image[] pictureImages;
    [SerializeField] RectTransform[] lines;    // guhit sa tamang pares
    [SerializeField] AudioSource voice;

    [Header("Kulay")]
    [SerializeField] Color darkPurple;
    [SerializeField] Color matchedColor;
    [SerializeField] Color wrongColor;

    readonly List<WordItem> left = new List<WordItem>();
    readonly List<WordItem> right = new List<WordItem>();
    int chosen = -1;
    int matched;

    public bool IsOpen => panel.activeSelf;

    public static bool Available => GameData.IsOlder;   // 6+ lang

    public void Show(WordItem first)
    {
        // ang salitang kasasagot lang, at iba pa (uunahin ang mga nahanap na)
        List<WordItem> round = new List<WordItem> { first };
        List<WordItem> found = new List<WordItem>();
        List<WordItem> others = new List<WordItem>();
        foreach (WordItem item in WordItem.All)
        {
            if (item == first) continue;
            if (GameData.IsFound(item.Word)) found.Add(item);
            else others.Add(item);
        }
        int count = Mathf.Min(pairs, words.Length);
        while (round.Count < count && found.Count + others.Count > 0)
        {
            List<WordItem> from = found.Count > 0 ? found : others;
            int pick = Random.Range(0, from.Count);
            round.Add(from[pick]);
            from.RemoveAt(pick);
        }

        Shuffle(round, left);
        Shuffle(round, right);
        chosen = -1;
        matched = 0;

        for (int i = 0; i < words.Length; i++)
        {
            bool used = i < round.Count;
            words[i].gameObject.SetActive(used);
            pictures[i].gameObject.SetActive(used);
            lines[i].gameObject.SetActive(false);
            if (!used) continue;

            words[i].interactable = true;
            pictures[i].interactable = true;
            words[i].GetComponentInChildren<TMP_Text>().text = left[i].Word.ToLower();
            pictureImages[i].sprite = right[i].Picture;
            PaintWord(i, Color.white, darkPurple);
            pictures[i].image.color = Color.white;
        }

        instruction.Show();
        VoiceButton.SetClips(null, null);
        panel.SetActive(true);
    }

    // pindot sa salita: piliin ito at iparinig
    public void TapWord(int number)
    {
        ClearWrong();
        if (chosen >= 0) PaintWord(chosen, Color.white, darkPurple);
        chosen = number;
        PaintWord(chosen, darkPurple, Color.white);
        instruction.Show();
        voice.Stop();
        voice.PlayOneShot(left[number].Voice);
    }

    // pindot sa larawan: tama ba para sa napiling salita?
    public void TapPicture(int number)
    {
        if (chosen < 0) return;
        ClearWrong();

        if (right[number] != left[chosen])
        {
            pictures[number].image.color = wrongColor;
            instruction.ShowOther(0);
            return;
        }

        words[chosen].interactable = false;
        pictures[number].interactable = false;
        PaintWord(chosen, matchedColor, darkPurple);
        pictures[number].image.color = matchedColor;
        DrawLine(lines[matched], (RectTransform)words[chosen].transform, (RectTransform)pictures[number].transform);

        chosen = -1;
        matched++;
        if (matched == left.Count) instruction.ShowOther(1);
        else instruction.Show();
    }

    public void Close()
    {
        panel.SetActive(false);
        controls.SetActive(true);
    }

    void ClearWrong()
    {
        for (int i = 0; i < right.Count; i++)
            if (pictures[i].interactable) pictures[i].image.color = Color.white;
    }

    void PaintWord(int number, Color box, Color text)
    {
        words[number].image.color = box;
        words[number].GetComponentInChildren<TMP_Text>().color = text;
    }

    // guhit mula kanan ng salita hanggang kaliwa ng larawan
    void DrawLine(RectTransform line, RectTransform word, RectTransform picture)
    {
        Vector2 from = word.anchoredPosition + Vector2.right * (word.rect.width * 0.5f);
        Vector2 to = picture.anchoredPosition + Vector2.left * (picture.rect.width * 0.5f);
        Vector2 step = to - from;

        line.anchoredPosition = (from + to) * 0.5f;
        line.sizeDelta = new Vector2(step.magnitude, 12f);
        line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(step.y, step.x) * Mathf.Rad2Deg);
        line.gameObject.SetActive(true);
    }

    static void Shuffle(List<WordItem> source, List<WordItem> result)
    {
        result.Clear();
        List<WordItem> bag = new List<WordItem>(source);
        while (bag.Count > 0)
        {
            int pick = Random.Range(0, bag.Count);
            result.Add(bag[pick]);
            bag.RemoveAt(pick);
        }
    }
}
