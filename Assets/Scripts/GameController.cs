using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Main Gamecontorller class which will hold the maximum reference of gameobjects and events
/// </summary>
public class GameController : MonoBehaviour
{
    [SerializeField] private LayoutController layoutController;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform boardRoot;
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;
    [SerializeField] private TMPro.TextMeshProUGUI turnsText;
    [SerializeField] private GameObject gameover;

    private EventManager _eventManager;
    private string jsonPath;

    private List<CardModel> cardModels = new List<CardModel>();
    private List<CardView> views = new List<CardView>();

    private CardView first;
    private CardView second;

    private bool _isValidating = false;

    private int score = 0;
    private int turns = 0;

    private SaveGameData _saveData;

    private void Awake()
    {
        _eventManager = new EventManager();
    }

    private void Start()
    {
        jsonPath = Path.Combine(Application.streamingAssetsPath, "CardData.json");
       StartCoroutine( Init());
    }

    /// <summary>
    /// Initialise the game loads data from json and we can easily modify levels using json
    /// </summary>
    /// <returns></returns>
    private IEnumerator Init()
    {
        _saveData = SaveGameManager.Load();

        yield return StartCoroutine(LoadFromJson());

        if (_saveData != null)
        {
            score = _saveData.score;
            turns = _saveData.turns;
            ApplySavedCardState();
        }
        else
        {
            Shuffle(cardModels);
        }

        SpawnCards();
        UpdateUI();
        RefreshViews();
    }
    /// <summary>
    /// Subscribing to the click event
    /// </summary>
    void OnEnable()
    {
        _eventManager.Subscribe<CardSelectedEvent>(OnCardSelected);
    }

    /// <summary>
    /// Unsubscribing to the click event
    /// </summary>
    void OnDisable()
    {
        _eventManager.Unsubscribe<CardSelectedEvent>(OnCardSelected);
    }

    /// <summary>
    /// Load the data from json handling case for android and pc
    /// </summary>
    /// <returns></returns>
    private IEnumerator LoadFromJson()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "CardData.json");
        string json = null;

#if UNITY_ANDROID && !UNITY_EDITOR
    using (UnityEngine.Networking.UnityWebRequest request =
        UnityEngine.Networking.UnityWebRequest.Get(path))
    {
        yield return request.SendWebRequest();

        if (request.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
        {
            Debug.LogError("JSON Load Failed: " + request.error);
            yield break;
        }

        json = request.downloadHandler.text;
    }
#else
        if (File.Exists(path))
        {
            json = File.ReadAllText(path);
        }
        else
        {
            Debug.LogError("JSON file not found at: " + path);
            yield break;
        }
#endif

        if (string.IsNullOrEmpty(json))
        {
            Debug.LogError("JSON content is empty!");
            yield break;
        }

        CardDeck deck = JsonUtility.FromJson<CardDeck>(json);

        if (deck == null || deck.cards == null)
        {
            Debug.LogError("JSON parsing failed!");
            yield break;
        }

        layoutController.Setup(deck.cards.Count);

        foreach (var data in deck.cards)
        {
            cardModels.Add(new CardModel(data.id, data.sprite));
        }

        if (_saveData == null)
            Shuffle(cardModels);
    }

    /// <summary>
    /// Spawns the cards based on count defined in json
    /// </summary>
    void SpawnCards()
    {
        foreach (var model in cardModels)
        {
            var obj = Instantiate(cardPrefab, boardRoot);
            var view = obj.GetComponent<CardView>();

            view.Initialize(model, _eventManager);
            views.Add(view);
        }
    }

    /// <summary>
    /// Core logic of game on card selected validated first card or second cards and wins
    /// </summary>
    /// <param name="e"></param>
    void OnCardSelected(CardSelectedEvent e)
    {
        if (_isValidating)
            return;
        AudioManager.Instance.PlayFlip();
        CardView view = e.Card;
        CardModel model = view._model;

        if (model.IsMatched || model.IsRevealed)
            return;

        model.Reveal();
        view.UpdateView();

        if (first == null)
        {
            first = view;
            return;
        }

        second = view;
        StartCoroutine(CheckMatch());
    }
    /// <summary>
    /// Validates win and blocks touch during validation
    /// </summary>
    /// <returns></returns>
    IEnumerator CheckMatch()
    {
        _isValidating = true;

        turns++;
        UpdateUI();
        SaveScoreProgress();

        yield return new WaitForSeconds(0.5f);

        if (first._model.SpriteName == second._model.SpriteName)
        {
            AudioManager.Instance.PlayMatch();
            first._model.SetMatched(true);
            second._model.SetMatched(true);

            score += 1;
            UpdateUI();
            SaveScoreProgress();
            SaveCardsProgress();

            first.gameObject.SetActive(false);
            second.gameObject.SetActive(false);

            if (AllCardsMatched())
            {
                AudioManager.Instance.PlayGameComplete();
                Debug.Log("Game Complete");
                SaveGameManager.Clear();
                ShowGameOver();
            }
        }
        else
        {
            AudioManager.Instance.PlayMismatch();
            first._model.Hide();
            second._model.Hide();
        }

        RefreshViews();

        first = null;
        second = null;
        _isValidating = false;
    }
    /// <summary>
    /// Checks if all cards matched to show gameover
    /// </summary>
    /// <returns></returns>
    bool AllCardsMatched()
    {
        foreach (var model in cardModels)
        {
            if (!model.IsMatched)
                return false;
        }
        return true;
    }
    /// <summary>
    /// Updates the card datd on every correct match and durinh init
    /// </summary>
    void RefreshViews()
    {
        foreach (var view in views)
            view.UpdateView();
    }
    /// <summary>
    /// Handles ui part to update score
    /// </summary>
    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        turnsText.text = "Turns: " + turns;
        if(gameover.activeInHierarchy)
            gameover.SetActive(false);
    }

    /// <summary>
    /// Shuffles cards before spawning
    /// </summary>
    /// <param name="list"></param>
    void Shuffle(List<CardModel> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            var temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    /// <summary>
    /// On game interruption validates number of played cards
    /// </summary>
    void ApplySavedCardState()
    {
        if (_saveData.cards == null)
            return;

        foreach (var saved in _saveData.cards)
        {
            var model = cardModels.Find(x => x.Id == saved.id);
            if (model != null)
                model.SetMatched(saved.isMatched);
        }
    }

    /// <summary>
    /// Holds score data
    /// </summary>
    void SaveScoreProgress()
    {
        if (_saveData == null)
            _saveData = new SaveGameData();

        _saveData.score = score;
        _saveData.turns = turns;

        SaveGameManager.Save(_saveData);
    }
    /// <summary>
    /// Holds played cards data
    /// </summary>
    void SaveCardsProgress()
    {
        if (_saveData == null)
            _saveData = new SaveGameData();

        _saveData.cards = new List<SaveCardData>();

        foreach (var model in cardModels)
        {
            _saveData.cards.Add(new SaveCardData
            {
                id = model.Id,
                isMatched = model.IsMatched
            });
        }

        SaveGameManager.Save(_saveData);
    }

    /// <summary>
    /// Reset everything and reload scene
    /// </summary>
    public void OnRestart()
    {
        SaveGameManager.Clear();
        SceneManager.LoadScene(0);
    }

    private void ShowGameOver()
    {
        gameover.SetActive(true);
    }
}
/// <summary>
/// Card data model
/// </summary>
[System.Serializable]
public class CardData
{
    public int id;
    public string sprite;
}
/// <summary>
/// List of card data
/// </summary>
[System.Serializable]
public class CardDeck
{
    public List<CardData> cards;
}
