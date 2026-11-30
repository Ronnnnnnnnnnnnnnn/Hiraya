using TMPro;
using UnityEngine;

public class LanguageText : MonoBehaviour
{
    [SerializeField, TextArea] string english;
    [SerializeField, TextArea] string filipino;

    void OnEnable() => Refresh();

    public void Refresh()
    {
        GetComponent<TMP_Text>().text = GameData.IsFilipino ? filipino : english;
    }
}