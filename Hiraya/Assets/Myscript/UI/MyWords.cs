using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyWords : MonoBehaviour
{
    [Header("Mga object")]
    [SerializeField] GameObject panel;
    [SerializeField] GameObject[] cards;
    [SerializeField] Image[] pictures;
    [SerializeField] TMP_Text[] names;
    [SerializeField] GameObject emptyText;    // kapag wala pang nahahanap
    [SerializeField] AudioSource voice;

    readonly List<WordItem> found = new List<WordItem>();

    public void Open()
    {
        found.Clear();
        foreach (WordItem item in WordItem.All)
            if (GameData.IsFound(item.Word)) found.Add(item);
        found.Sort((a, b) => string.Compare(a.Word, b.Word, System.StringComparison.OrdinalIgnoreCase));   // A to Z

        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].SetActive(i < found.Count);
            if (i >= found.Count) continue;

            pictures[i].sprite = found[i].Picture;
            names[i].text = found[i].Word.ToLower();
        }

        emptyText.SetActive(found.Count == 0);
        VoiceButton.SetClips(null, null);   // wala pang recording para sa screen
        panel.SetActive(true);
    }

    // speaker ng bawat card
    public void Speak(int number)
    {
        voice.Stop();
        voice.PlayOneShot(found[number].Voice);
    }

    public void Close() => panel.SetActive(false);
}
