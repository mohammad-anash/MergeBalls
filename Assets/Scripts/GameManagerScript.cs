using UnityEngine;
using UnityEngine.UIElements;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript Instance;

    private int totalScore = 0;
    private Button Play;
    private Button Quit;
    private Button MuteAudio;
    private TextElement ScoreText;
    private VisualElement MainContainer;
    private VisualElement Container;

    public bool isGameStart;

    public UIDocument UI;
    public AudioSource backgroundMusic;

    private bool isMute = false;

    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        var root = UI.rootVisualElement;

        Play = root.Q<Button>("Play");
        Quit = root.Q<Button>("Quit");
        MuteAudio = root.Q<Button>("MuteAudio");
        ScoreText = root.Q<TextElement>("Score");
        MainContainer = root.Q<VisualElement>("MainContainer");
        Container = root.Q<VisualElement>("Container");

        Play.clicked += OnPlayClicked;
        Quit.clicked += OnQuitClicked;
        MuteAudio.clicked += OnMuteAudioClicked;
    }

    private void OnPlayClicked()
    {
        isGameStart = true;
        MainContainer.style.display = DisplayStyle.None;
        ScoreText.style.visibility = Visibility.Visible;
        Container.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
    }

    private void OnQuitClicked()
    {
        Application.Quit();
    }

    private void OnMuteAudioClicked()
    {
        isMute = !isMute;

        if (isMute)
        {
            MuteAudio.text = "PlayAudio";
            backgroundMusic.Stop();
        }
        else
        {
            MuteAudio.text = "MuteAudio";
            backgroundMusic.Play();
        }
    }

    public void AddScore(int scoreToAdd)
    {
        totalScore += scoreToAdd;
        ScoreText.text = "Score: " + totalScore;
    }
}