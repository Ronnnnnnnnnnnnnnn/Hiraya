using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] string gameScene = "PlayingScene";
    [SerializeField] GameObject titleScreen;
    [SerializeField] GameObject ageScreen;
    [SerializeField] GameObject characterScreen;
    [SerializeField] GameObject boyFrame;
    [SerializeField] GameObject girlFrame;
    [SerializeField] GameObject settingsScreen;
    [SerializeField] GameObject settingsButton;
    GameObject beforeSettings;

    void Start()
    {
        Show(titleScreen);
        ShowSelected();
    }

    public void Play()
    {
        if (PlayerPrefs.GetInt("my_setup_done", 0) == 1) StartGame();
        else Show(ageScreen);
    }

    public void ChooseAge(int age)
    {
        GameData.Age = age;
        Show(characterScreen);
    }

    public void SelectCharacter(int character)
    {
        GameData.Character = character;
        ShowSelected();
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("my_setup_done", 1);
        Invoke(nameof(LoadGame), 0.25f);
    }

    public void Back() => Show(titleScreen);

    public void OpenSettings()
    {
        beforeSettings = titleScreen;
        if (ageScreen.activeSelf) beforeSettings = ageScreen;
        if (characterScreen.activeSelf) beforeSettings = characterScreen;
        Show(settingsScreen);
    }

    public void CloseSettings() => Show(beforeSettings);

    void Show(GameObject screen)
    {
        titleScreen.SetActive(screen == titleScreen);
        ageScreen.SetActive(screen == ageScreen);
        characterScreen.SetActive(screen == characterScreen);
        settingsScreen.SetActive(screen == settingsScreen);
        settingsButton.SetActive(screen != settingsScreen);
    }

    void ShowSelected()
    {
        boyFrame.SetActive(GameData.Character == 0);
        girlFrame.SetActive(GameData.Character == 1);
    }

    void LoadGame() => SceneManager.LoadScene(gameScene);
}