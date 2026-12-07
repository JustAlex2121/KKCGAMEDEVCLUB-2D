using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _TitlePanel;

    private Button startButton;
    private GameManager gameManager;

    public GameObject card;

    private void OnEnable()
    {
        GameManager.OnGameStateChanged += GameManagerOnOnGameStateChanged;
    }

    private void Start()
    {
        startButton = GetComponent<Button>();
        gameManager = Object.FindAnyObjectByType<GameManager>();

        UpdateTitlePanel();
    }

    private void OnDisable()
    {
        GameManager.OnGameStateChanged -= GameManagerOnOnGameStateChanged;
    }

    private void GameManagerOnOnGameStateChanged(GameState state)
    {
        if (_TitlePanel != null)
        {
            _TitlePanel.SetActive(state == GameState.Title);
        }
    }

    private void UpdateTitlePanel()
    {
        if (_TitlePanel != null && gameManager != null)
        {
            _TitlePanel.SetActive(gameManager.State == GameState.Title);
        }
    }

    public void OnButtonClicked()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.UpdateGameState(GameState.PlayerTurn);
        AudioManager.Instance.Play(AudioManager.SoundType.startButtonClicked);
    }
}

