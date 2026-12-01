using System;
using TMPro;
using UnityEngine;

public class LanguageText : MonoBehaviour
{
    [Serializable]
    public class Message
    {
        public string name;                    // para saan ang mensahe
        [TextArea] public string english;
        [TextArea] public string filipino;
    }

    [SerializeField, TextArea] string english;
    [SerializeField, TextArea] string filipino;

    [Header("Iba pang mensahe ng text na ito ({0} = salita)")]
    [SerializeField] Message[] others;

    int current = -1;      // -1 = ang English / Filipino sa itaas
    object[] words;        // isinisingit sa {0}, {1}

    void OnEnable() => Refresh();

    public void Show(params object[] newWords) => ShowOther(-1, newWords);

    public void ShowOther(int number, params object[] newWords)
    {
        current = number;
        words = newWords;
        Refresh();
    }

    public void Refresh()
    {
        string text;
        if (current < 0) text = GameData.IsFilipino ? filipino : english;
        else text = GameData.IsFilipino ? others[current].filipino : others[current].english;

        if (words != null && words.Length > 0) text = string.Format(text, words);
        GetComponent<TMP_Text>().text = text;
    }

    // ang nakasulat ngayon (hal. pangalan ng lugar)
    public string Text()
    {
        Refresh();
        return GetComponent<TMP_Text>().text;
    }
}
