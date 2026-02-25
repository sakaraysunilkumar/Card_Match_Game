
/// <summary>
/// Card model where we define properties of card
/// </summary>
public class CardModel 
{
    public int Id;
    public string SpriteName;

    public bool IsRevealed;
    public bool IsMatched;

    public CardModel(int id, string sprite)
    {
        Id = id;
        SpriteName = sprite;
    }

    public void Reveal() => IsRevealed = true;
    public void Hide() => IsRevealed = false;
    public void SetMatched(bool value) => IsMatched = value;
}
