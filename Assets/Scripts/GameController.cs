using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Main Gamecontorller class which will hold the maximum reference of gameobjects and events
/// </summary>
public class GameController : MonoBehaviour
{
    [SerializeField] private LayoutController layoutController;
    [SerializeField] private int rows = 2;
    [SerializeField] private int columns = 2;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform boardRoot;

    private EventManager _eventManager;
    private string jsonPath;
    private List<CardModel> cardModels = new List<CardModel>();
    private List<CardView> views = new List<CardView>();
    private CardModel first;
    private CardModel second;
    private void Awake()
    {
        _eventManager = new EventManager();
    }

    private void Start()
    {
        layoutController.Setup(rows, columns);
        jsonPath = Path.Combine(Application.streamingAssetsPath, "CardData.json");

        LoadFromJson();
        SpawnCards();
    }
   
    void OnEnable()
    {
        _eventManager.Subscribe<CardSelectedEvent>(OnCardSelected);
    }

    void OnDisable()
    {
        _eventManager.Unsubscribe<CardSelectedEvent>(OnCardSelected);
    }

    /// <summary>
    /// Loading the dynamic data from json where can be modified and extensible in game even after
    /// production since the file is in streaming assets.
    /// </summary>
    void LoadFromJson()
    {
        string json = File.ReadAllText(jsonPath);
        CardDeck deck = JsonUtility.FromJson<CardDeck>(json);

        foreach (var data in deck.cards)
        {
            cardModels.Add(new CardModel(data.id, data.sprite));
        }

        Shuffle(cardModels);
    }

    /// <summary>
    /// Spawn cards based on defined data in json
    /// </summary>
    void SpawnCards()
    {
        for (int i = 0; i < cardModels.Count; i++)
        {
            var obj = Instantiate(cardPrefab, boardRoot);
            var view = obj.GetComponent<CardView>();

            view.Initialize(cardModels[i], _eventManager);
            views.Add(view);
        }
    }

    /// <summary>
    /// Card validation on select weather it is selected first or second.
    /// </summary>
    /// <param name="e"></param>
    void OnCardSelected(CardSelectedEvent e)
    {
        CardModel selected = e.Card;

        if (selected.IsMatched || selected.IsRevealed)
            return;

        selected.Reveal();

        if (first == null)
        {
            first = selected;
        }
        else
        {
            second = selected;
            CheckMatch();
        }

        RefreshViews();
    }

    /// <summary>
    /// Card validation on select weather it is  matched or unmatched.
    /// </summary>
    void CheckMatch()
    {
        if (first.MatchId == second.MatchId)
        {
            first.SetMatched();
            second.SetMatched();
        }
        else
        {
            StartCoroutine(HideAfterDelay(first, second));
        }

        first = null;
        second = null;
    }

    /// <summary>
    /// If is not a matched case we are hiding the cards
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    IEnumerator HideAfterDelay(CardModel a, CardModel b)
    {
        yield return new WaitForSeconds(1f);

        a.Hide();
        b.Hide();

        RefreshViews();
    }

    void RefreshViews()
    {
        foreach (var view in views)
            view.UpdateView();
    }

    void Shuffle(List<CardModel> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            var temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}

[System.Serializable]
public class CardData
{
    public int id;
    public string sprite;
}

[System.Serializable]
public class CardDeck
{
    public List<CardData> cards;
}
