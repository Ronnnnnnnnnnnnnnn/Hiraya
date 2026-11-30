using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LanguageSwitch : MonoBehaviour
{
    [SerializeField] Image filipinoButton;
    [SerializeField] Image englishButton;

    readonly Color darkPurple = new Color32(0x30, 0x24, 0x63, 255);

    void Start() => ShowSelected();

    public void SetFilipino(bool filipino)
    {
        GameData.IsFilipino = filipino;
        foreach (LanguageText item in FindObjectsByType<LanguageText>(FindObjectsSortMode.None))
            item.Refresh();
        ShowSelected();
    }

    void ShowSelected()
    {
        Paint(filipinoButton, GameData.IsFilipino);
        Paint(englishButton, !GameData.IsFilipino);
    }

    void Paint(Image button, bool selected)
    {
        button.color = selected ? darkPurple : Color.white;
        button.GetComponentInChildren<TMP_Text>().color = selected ? Color.white : darkPurple;
    }
}