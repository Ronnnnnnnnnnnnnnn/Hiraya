using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapMenu : MonoBehaviour
{
    // 0 = School, 1 = Home sa lahat ng listahan
    [Header("Mga object")]
    [SerializeField] GameObject panel;
    [SerializeField] GameObject controls;
    [SerializeField] Player player;
    [SerializeField] WordCard card;
    [SerializeField] Transform[] rooms;          // School, Home
    [SerializeField] Transform[] outsideSpots;   // OutsideSchool, OutsideHome
    [SerializeField] Image[] placeTiles;         // pin sa mapa
    [SerializeField] Image[] placeButtons;       // button sa listahan
    [SerializeField] Image[] placeMarks;         // bilog na may arrow
    [SerializeField] LanguageText goText;
    [SerializeField] LanguageText doneText;
    [SerializeField] LanguageText[] placeNames;   // pangalan sa listahan

    [Header("Kulay")]
    [SerializeField] Color[] markColors;     // kulay ng bilog ng bawat lugar
    [SerializeField] Color selectedColor;    // dark purple, gaya ng language buttons

    int selected;

    // kusang bubukas ang mapa kapag natapos ang isang lugar, pagbalik sa paglalakad
    void Update()
    {
        if (panel.activeSelf || card.IsOpen || Time.timeScale == 0f) return;

        for (int place = 0; place < rooms.Length; place++)
        {
            string shown = "map_shown_" + rooms[place].name;
            if (PlayerPrefs.GetInt(shown, 0) == 1 || !IsComplete(place)) continue;

            PlayerPrefs.SetInt(shown, 1);   // isang beses lang
            PlayerPrefs.Save();
            Open();
            doneText.gameObject.SetActive(true);
            doneText.Show(Name(place));
            return;
        }
    }

    public void Open()
    {
        player.Move(Vector3.zero);
        controls.SetActive(false);
        panel.SetActive(true);
        doneText.gameObject.SetActive(false);
        VoiceButton.SetClips(null, null);   // wala pang recording para sa mapa
        Select(NextPlace());
    }

    public void Select(int place)
    {
        selected = place;
        for (int i = 0; i < placeTiles.Length; i++)
        {
            bool chosen = i == place;
            Paint(placeTiles[i], chosen);
            Paint(placeButtons[i], chosen);
            placeMarks[i].color = chosen ? Color.white : markColors[i];
        }
        goText.Show(Name(place));
    }

    public void Go()
    {
        Close();
        Vector3 spot = outsideSpots[selected].position;
        player.transform.position = spot;
        player.GetComponent<Rigidbody>().position = spot;
    }

    public void Close()
    {
        panel.SetActive(false);
        controls.SetActive(true);
    }

    // dark purple at puting text kapag napili
    void Paint(Image button, bool chosen)
    {
        button.color = chosen ? selectedColor : Color.white;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>();
        if (label != null) label.color = chosen ? Color.white : selectedColor;   // ang pin na icon lang ay walang text
    }

    string Name(int place) => placeNames[place].Text();

    // unang lugar na hindi pa tapos
    int NextPlace()
    {
        for (int place = 0; place < rooms.Length; place++)
            if (!IsComplete(place)) return place;
        return 0;
    }

    bool IsComplete(int place)
    {
        int found = 0;
        int total = 0;
        foreach (WordItem item in WordItem.All)
        {
            if (!item.transform.IsChildOf(rooms[place])) continue;
            total++;
            if (GameData.IsFound(item.Word)) found++;
        }
        return total > 0 && found == total;
    }
}
