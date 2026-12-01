using UnityEngine;

public static class GameData
{
    public static int Age
    {
        get => PlayerPrefs.GetInt("my_age", 3);
        set => PlayerPrefs.SetInt("my_age", value);
    }

    public static int Character   // 0 = Boy, 1 = Girl
    {
        get => PlayerPrefs.GetInt("my_character", 0);
        set => PlayerPrefs.SetInt("my_character", value);
    }

    public static bool IsOlder => Age >= 6;

    public static bool IsFound(string word) => PlayerPrefs.GetInt("found_" + word.ToLower(), 0) == 1;

    public static void MarkFound(string word)
    {
        PlayerPrefs.SetInt("found_" + word.ToLower(), 1);
        PlayerPrefs.Save();
    }

    public static bool IsFilipino
    {
        get => PlayerPrefs.GetInt("my_language", 0) == 1;
        set => PlayerPrefs.SetInt("my_language", value ? 1 : 0);
    }

    public static int MusicLevel   // 0 to 4
    {
        get => PlayerPrefs.GetInt("my_music", 4);
        set => PlayerPrefs.SetInt("my_music", Mathf.Clamp(value, 0, 4));
    }

    public static int SfxLevel     // 0 to 4
    {
        get => PlayerPrefs.GetInt("my_sfx", 4);
        set => PlayerPrefs.SetInt("my_sfx", Mathf.Clamp(value, 0, 4));
    }
}