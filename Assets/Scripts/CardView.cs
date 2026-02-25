
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles card visuals , validates view , holds event references 
/// </summary>
public class CardView : MonoBehaviour
{
    [SerializeField] private Image frontImage;
    [SerializeField] private Image backImage;
    [SerializeField] private Button button;

    public CardModel _model;
    private EventManager _eventManager;

    /// <summary>
    /// Initialse the cards using card model and assigns the events
    /// </summary>
    /// <param name="model"></param>
    /// <param name="eventBus"></param>
    public void Initialize(CardModel model, EventManager eventBus)
    {
        _model = model;
        _eventManager = eventBus;

        Sprite sprite = Resources.Load<Sprite>("Sprites/" + _model.SpriteName);
        if (sprite != null)
            frontImage.sprite = sprite;
        else
            Debug.LogError("Sprite not found: " + _model.SpriteName);

        button.onClick.AddListener(OnClicked);
        UpdateView();
    }

    /// <summary>
    /// Updates the view of the cards after validation
    /// </summary>
    public void UpdateView()
    {
        if (backImage != null && frontImage != null)
        {
            backImage.gameObject.SetActive(!_model.IsRevealed);
            frontImage.gameObject.SetActive(_model.IsRevealed);
        }

        if (_model.IsMatched && gameObject != null)
            gameObject.SetActive(false);
    }

    /// <summary>
    /// On click event to address user click on cards
    /// </summary>
    private void OnClicked()
    {
        _eventManager.Publish(new CardSelectedEvent(this));
    }
}
